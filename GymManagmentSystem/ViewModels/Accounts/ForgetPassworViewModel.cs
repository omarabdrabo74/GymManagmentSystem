using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ViewModels.Accounts
{
    public class ForgetPassworViewModel
    {
        [Required(ErrorMessage = "Email is Required ")]
        [EmailAddress(ErrorMessage = "Enter Valid Email")]
        public string Email { get; set; }
    }
}
