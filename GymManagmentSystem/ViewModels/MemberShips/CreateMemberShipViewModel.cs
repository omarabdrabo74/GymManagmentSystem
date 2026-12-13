using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace MVC06.ViewModels.MemberShips
{
    public class CreateMemberShipViewModel
    {
        [Required(ErrorMessage ="please choose a Plan")]
        [Display(Name ="Plan")]
        public int PlanId { get; set; }
        [Required(ErrorMessage = "please choose member")]
        [Display(Name = "Member")]
        public int MemberId { get; set; }
        [DataType(DataType.DateTime)]
        [Display(Name ="Start Date")]
        public DateTime? StartDate { get; set; }
    }
}
