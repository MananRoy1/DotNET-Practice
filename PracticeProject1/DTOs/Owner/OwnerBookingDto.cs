using PracticeProject1.Models;

namespace PracticeProject1.DTOs.Owner
{
    public class OwnerBookingDto
    {
        public Guid BookingId { get; set; }

        public string? TurfName { get; set; }

        public string? PlayerName { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly StartTime { get; set; }

        public decimal Amount { get; set; }

        public BookingStatus Status { get; set; }
    }
}
