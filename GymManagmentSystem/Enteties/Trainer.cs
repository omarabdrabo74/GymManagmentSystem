using MVC05.Enteties.Enums;

namespace MVC05.Enteties
{
    public class Trainer:GymUser
    {
     
        //createdat--->hiredate
        public Speciality Speciality { get; set; }
        public ICollection<Session> sessions { get; set; }
    }
}
