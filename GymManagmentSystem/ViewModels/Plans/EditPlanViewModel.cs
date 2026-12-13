using System.ComponentModel.DataAnnotations;

namespace MVC05.ViewModels.Plans
{
    public class EditPlanViewModel
    {
        [Display(Name ="Name")]
        public string PlanName { get; set; }
        [Required(ErrorMessage = "DurationDays is Required")]
        [Range(1,365,ErrorMessage = "DurationDays between 1 and 365 ")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage ="Description is Required")]
        [StringLength(200),MinLength(5)]
        public string Description { get; set; }
        [Required(ErrorMessage = "Price is Required")]
        [Range(0.01, 1000, ErrorMessage = "price must be greater than 1 ")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
    }
}
