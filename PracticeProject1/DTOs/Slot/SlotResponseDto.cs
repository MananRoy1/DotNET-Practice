namespace PracticeProject1.DTOs.Slot
{
    public class SlotResponseDto
    {
        public Guid Id { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public bool IsBooked { get; set; }
    }
}
