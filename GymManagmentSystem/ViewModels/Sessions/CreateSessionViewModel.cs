using System.ComponentModel.DataAnnotations;

namespace MVC06.ViewModels.Sessions
{
    public class CreateSessionViewModel: IValidatableObject
    {
        [Required(ErrorMessage = "Description is Required")]
        [StringLength(500, MinimumLength = 3, ErrorMessage = "Description Must Be Between 3 and 500 chars")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Please Choose a Trainer")]
        [Range(1, int.MaxValue, ErrorMessage = "Please Choose a Trainer")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }

        [Required(ErrorMessage = "Capacity is Required")]
        [Range(1, 25, ErrorMessage = "Capacity must be between 1 and 25")]
        public int? Capacity { get; set; }

        [Required(ErrorMessage = "Start Date is Required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date & Time")]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "End Date is Required")]
        [DataType(DataType.DateTime)]
        [Display(Name = "End Date & Time")]
        public DateTime? EndDate { get; set; }
        // Rules that compare two properties (or compare with "now") can't be done with a single attribute
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDate.HasValue && StartDate.Value <= DateTime.Now)
                yield return new ValidationResult("Start date must be in the future", new[] { nameof(StartDate) });

            if (StartDate.HasValue && EndDate.HasValue && EndDate.Value <= StartDate.Value)
                yield return new ValidationResult("End date must be after the start date", new[] { nameof(EndDate) });
        }
    }
}
