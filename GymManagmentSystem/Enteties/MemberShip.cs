using System.ComponentModel.DataAnnotations.Schema;

namespace MVC05.Enteties
{
    public class MemberShip:BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Plan plan { get; set; }
        public Member member { get; set; }
        public int planId { get; set; }
        public int memberId { get; set; }
        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing"
                               : EndDate > DateTime.Now ? "Active"
                                : "Expired";
    }
}
