using Microsoft.EntityFrameworkCore;
using PracticeProject1.Data;
using PracticeProject1.DTOs.Booking;
using PracticeProject1.Models;

namespace PracticeProject1.Services
{
    public class BookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Booking> CreateBooking(Guid userId, CreateBookingDto dto)
        {
            var slot = await _context
                .Slots.Include(s => s.Id)
                .FirstOrDefaultAsync(s => s.Id == dto.SlotId);

            if (slot == null)
                throw new Exception("Slot not found");

            if (slot.IsBooked)
                throw new Exception("Slot is already booked");

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                SlotId = slot.Id,
                TurfId = slot.TurfId,
                TotalAmount = slot.Turf.PricePerHour,
                BookingStatus = BookingStatus.Confirmed,
                PaymentStatus = PaymentStatus.Pending,
            };
            slot.IsBooked = true;
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<List<BookingResponseDto>> GetUserBookings(Guid userId)
        {
            return await _context
                .Bookings.Where(b => b.UserId == userId)
                .Include(b => b.Turf)
                .Include(b => b.Slot)
                .Select(b => new BookingResponseDto
                {
                    Id = b.Id,
                    TurfName = b.Turf.Name,
                    Date = b.Slot.Date,
                    StartTime = b.Slot.StartTime,
                    EndTime = b.Slot.EndTime,
                    Price = b.TotalAmount,
                    BookingStatus = BookingStatus.Confirmed,
                    PaymentStatus = PaymentStatus.Pending,
                })
                .ToListAsync();
        }

        public async Task CancelBooking(Guid bookingId)
        {
            var booking = await _context
                .Bookings.Include(b => b.Slot)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
                throw new Exception("Booking not found");

            booking.BookingStatus = BookingStatus.Cancelled;

            booking.Slot.IsBooked = false;

            await _context.SaveChangesAsync();
        }
    }
}
