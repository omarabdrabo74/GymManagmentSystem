using MVC05.Enteties.Enums;

namespace MVC05.Enteties
{
    public class GymUser:BaseEntity
    {
  
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
