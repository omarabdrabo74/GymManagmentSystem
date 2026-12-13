using System.ComponentModel.DataAnnotations.Schema;

namespace MVC05.Enteties
{
    public class Session:BaseEntity
    {

        public string Description { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Trainer trainer { get; set; } //navigationproeperty
        public int trainerId { get; set; } //fk

        // Status is calculated, NOT stored in the database (same idea as MemberShip.Status)
        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcoming"
                               : EndDate > DateTime.Now ? "Ongoing"
                               : "Completed";
    }
}
