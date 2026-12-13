using MVC05.Enteties.Enums;
using System.ComponentModel.DataAnnotations;

namespace MVC05.ViewModels.Trainers
{
    public class UpdateTrainerViewModel
    {
        // Read-Only (shown in the page title, not editable)
        public string? Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 chars")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number must be valid as egyptian numbers")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Specialty is Required")]
        [Display(Name = "Specialty")]
        public Speciality? Speciality { get; set; }

        [Required(ErrorMessage = "Building Number is Required")]
        [Range(1, 9000, ErrorMessage = "Building Number must be between 1 and 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is Required")]
        [StringLength(30, ErrorMessage = "Street can't be longer than 30 chars")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers and spaces")]
        public string Street { get; set; }

        [Required(ErrorMessage = "City is Required")]
        [StringLength(30, ErrorMessage = "City can't be longer than 30 chars")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        public string City { get; set; }
    }
}
