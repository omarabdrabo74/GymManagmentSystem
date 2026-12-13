using GymManagmentSystem.Enteties.Identity;
using GymManagmentSystem.MailHelpers;
using GymManagmentSystem.Services.Interfaces;
using GymManagmentSystem.ViewModels.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagmentSystem.Controllers
{
    public class AccountController:Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IMailService _mailService;

        public AccountController(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager,IMailService mailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mailService = mailService;
        }
        #region Login
        [HttpGet, AllowAnonymous]
        public IActionResult Login()
        {

            return View();
        }
        [HttpPost, AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if (!ModelState.IsValid) return View(login);
            //check email
            var user = await _userManager.FindByEmailAsync(login.Email);
            if (user != null)
            {
                //check password
                //generate cookies
                var result = await _signInManager.PasswordSignInAsync(user, login.Password, login.RememberMe, true);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");

                }
                if (result.IsLockedOut)
                {

                    ModelState.AddModelError(string.Empty, "Account is locked. try after 5 Minutes");
                    return View(login);
                }

            }


            ModelState.AddModelError(string.Empty, "Invalid email or password");
            return View(login);
        }
        #endregion
        #region Logout
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
        #endregion
        #region AccessDenied
        public IActionResult AccessDenied()
        {
            return View();
        }
        #endregion
        #region ForgetPassword
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ForgetPassworViewModel forgetPassworViewModel)
        {
            if (!ModelState.IsValid) return View(forgetPassworViewModel);
            //sendemail-->link
          var user=await  _userManager.FindByEmailAsync(forgetPassworViewModel.Email);
            if(user is not null)
            {
                //generate token
                var token=await _userManager.GeneratePasswordResetTokenAsync(user);
           
                //generate link
           var reset=     Url.Action("ResetPassword", "Account", new
                {
                    email = forgetPassworViewModel.Email,
                    token = token
                }
                ,Request.Scheme);
                //send email
                await _mailService.SendEmailAsync(new MailHelpers.Email()
                {
                    To = forgetPassworViewModel.Email,
                    Subject = "Reset Password",
                    Body = EmailTemplates.ResetPassword(user.FirstName, reset)
                });
            }
            return RedirectToAction("CheckYourInbox");
        }
        [HttpGet]
        public IActionResult CheckYourInbox()
        {
            return View();
        }
        #endregion
        #region ResetPassword
        [HttpGet]
        public IActionResult ResetPassword(string email,string token)
        {
            if (email is null || token is null) return BadRequest();

            return View( new ResetPasswordViewModel() {Email=email,Token=token});
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel resetPasswordViewModel)
        {
            if (!ModelState.IsValid) return View(resetPasswordViewModel);
            var user = await _userManager.FindByEmailAsync(resetPasswordViewModel.Email);
            if(user is  null)
            {
              return  RedirectToAction("Login");
            }
         var result=await   _userManager.ResetPasswordAsync(user, resetPasswordViewModel.Token, resetPasswordViewModel.NewPassword);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "passsword changed pls login";
                return RedirectToAction("Login");
            }
            foreach (var item in result.Errors) {
                ModelState.AddModelError(string.Empty, item.Description);
            
            }
            return View(resetPasswordViewModel);
        }


        #endregion
    }
}
