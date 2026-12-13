using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels.Accounts
{
    public class ResetPasswordViewModel
    {
        public string Email { get; set; }
        public string Token { get; set; }




        [Required(ErrorMessage = " new password is Required ")]
        [Display (Name =" new password ")]
        [DataType (DataType.Password)]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "confirm the  new password  ")]
        [DataType(DataType.Password)]
        [Compare("NewPassword",ErrorMessage ="passwords don't match")]
        public string ConfirmPassword { get; set; }
        
    }
}
