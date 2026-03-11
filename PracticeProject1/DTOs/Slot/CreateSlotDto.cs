namespace PracticeProject1.DTOs.Slot
{
    public class CreateSlotDto
    {
        public Guid TurfId { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }
    }
}
