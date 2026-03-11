namespace PracticeProject1.Models
{
    public class Slot
    {
        public Guid Id { get; set; }

        public Guid TurfId { get; set; }
        public Turf Turf { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public bool IsBooked { get; set; } = false;
    }
}
