namespace MVC05.ViewModels.Trainers
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Speciality { get; set; }
        public string Address { get; set; }

        // "Mohamed Ahmed" --> "MA"  (used for the avatar circle)
        public string Initials =>
            string.Concat((Name ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Take(2)
                .Select(w => char.ToUpper(w[0])));
    }
}
