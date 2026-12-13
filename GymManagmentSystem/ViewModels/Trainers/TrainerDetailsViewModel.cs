namespace MVC05.ViewModels.Trainers
{
    public class TrainerDetailsViewModel : TrainerViewModel
    {
        public string Gender { get; set; }
        public string? DateOfBirth { get; set; }
        public string HireDate { get; set; }
        public bool HasSessions { get; set; }
    }
}
