using MVC05.Enteties.Enums;

namespace MVC05.ViewModels.Members
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Gender Gender { get; set; }
    }
}
