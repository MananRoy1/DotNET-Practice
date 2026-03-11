using static PracticeProject1.Models.Booking;

namespace PracticeProject1.Models
{
    public enum BookingStatus { 
        Pending = 0, 
        Confirmed = 1, 
        Cancelled = 2
    }

    public enum PaymentStatus { 
        Pending = 0, 
        Paid = 1, 
        Failed = 2, 
        Refunded = 3
    }

    public class Booking
    {
        public Guid Id { get; set; }

        public Guid TurfId { get; set; }
        public Turf Turf { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; }

        public Guid SlotId { get; set; }
        public Slot Slot { get; set; }

        public decimal TotalAmount { get; set; }

        public BookingStatus BookingStatus{ get; set; } = BookingStatus.Pending;

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
