using PracticeProject1.Models;

namespace PracticeProject1.DTOs.Booking
{
    public class BookingResponseDto
    {
        public Guid Id { get; set; }
        public string TurfName { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public decimal Price { get; set; }
        public BookingStatus BookingStatus { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
    }
}
