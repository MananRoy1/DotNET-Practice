using Microsoft.EntityFrameworkCore;
using PracticeProject1.Data;
using PracticeProject1.DTOs.Owner;
using PracticeProject1.Models;

namespace PracticeProject1.Services
{
    public class OwnerService
    {
        private readonly AppDbContext _context;

        public OwnerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<OwnerTurfDto>> GetOwnerTurfs(Guid ownerId)
        {
            return await _context
                .Turfs.Where(t => t.OwnerId == ownerId)
                .Select(t => new OwnerTurfDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Location = t.Location,
                    PricePerHour = t.PricePerHour,
                    TotalSlots = t.Slots.Count(),
                    TotalBookings = _context.Bookings.Count(b => b.TurfId == t.Id),
                })
                .ToListAsync();
        }

        public async Task<List<OwnerBookingDto>> GetOwnerBookings(Guid ownerId)
        {
            return await _context
                .Bookings.Include(b => b.User)
                .Include(b => b.Turf)
                .Include(b => b.Slot)
                .Where(b => b.Turf.OwnerId == ownerId)
                .Select(b => new OwnerBookingDto
                {
                    BookingId = b.Id,
                    TurfName = b.Turf.Name,
                    PlayerName = b.User.Name,
                    Date = b.Slot.Date,
                    StartTime = b.Slot.StartTime,
                    Amount = b.TotalAmount,
                    Status = b.BookingStatus,
                })
                .ToListAsync();
        }

        public async Task<decimal> GetOwnerRevenue(Guid ownerId)
        {
            return await _context
                .Bookings.Where(b =>
                    b.Turf.OwnerId == ownerId && b.BookingStatus == BookingStatus.Confirmed
                )
                .SumAsync(b => b.TotalAmount);
        }

        public async Task<OwnerStatsDto> GetOwnerStats(Guid ownerId)
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var totalTurfs = await _context.Turfs.CountAsync(t => t.OwnerId == ownerId);
            var totalBookings = await _context.Bookings.CountAsync(t => t.Turf.OwnerId == ownerId);
            var revenue = await GetOwnerRevenue(ownerId);
            var todayBookings = await _context.Bookings.CountAsync(b =>
                b.Turf.OwnerId == ownerId && b.Slot.Date == today
            );

            return new OwnerStatsDto
            {
                TotalTurfs = totalTurfs,
                TodayBookings = todayBookings,
                TotalRevenue = revenue,
                TotalBookings = totalBookings,
            };
        }
    }
}
