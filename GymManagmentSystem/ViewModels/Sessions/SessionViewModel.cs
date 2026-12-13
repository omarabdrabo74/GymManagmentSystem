namespace MVC06.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TrainerId { get; set; }
        public string TrainerName { get; set; }
        public string Status { get; set; }   // Upcoming / Ongoing / Completed

        // e.g. "1h 00m"
        public string Duration
        {
            get
            {
                var d = EndDate - StartDate;
                return $"{(int)d.TotalHours}h {d.Minutes:00}m";
            }
        }
    }
}
