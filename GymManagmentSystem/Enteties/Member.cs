using MVC05.Enteties.Enums;

namespace MVC05.Enteties
{
    public class Member:GymUser
    {
      
    //createdat---->joindate
        public string? Photo { get; set; }
        public ICollection<MemberShip> plans { get; set; }

    }
}
