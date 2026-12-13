namespace MVC05.ViewModels.Members
{
    public class MemberDetailsViewModel:MemberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }
        //current plan
        public string? PlanName { get; set; }
        public string? MemberShipStatus { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }
       
    }
}
