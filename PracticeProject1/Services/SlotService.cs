using Microsoft.EntityFrameworkCore;
using PracticeProject1.Data;
using PracticeProject1.DTOs.Slot;
using PracticeProject1.Models;

namespace PracticeProject1.Services
{
    public class SlotService
    {
        private readonly AppDbContext _context;

        public SlotService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateSlot(CreateSlotDto dto)
        {
            var slotExists = await _context.Slots.AnyAsync(s =>
                s.TurfId == dto.TurfId && s.Date == dto.Date && s.StartTime == dto.StartTime
            );

            if (slotExists)
            {
                throw new Exception("Slot already exists");
            }

            var slot = new Slot
            {
                Id = Guid.NewGuid(),
                TurfId = dto.TurfId,
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                IsBooked = false,
            };

            _context.Slots.Add(slot);
            await _context.SaveChangesAsync();
        }

        public async Task<List<SlotResponseDto>> GetAllSlots(Guid turfId, DateOnly date)
        {
            return await _context
                .Slots.Where(s => s.TurfId == turfId && s.Date == date)
                .Select(s => new SlotResponseDto
                {
                    Id = s.Id,
                    Date = s.Date,
                    StartTime = s.StartTime,
                    EndTime = s.EndTime,
                    IsBooked = s.IsBooked,
                })
                .ToListAsync();
        }

        public async Task DeleteSlot(Guid slotId)
        {
            var slot = await _context.Slots.FindAsync(slotId);

            if (slot == null)
                throw new Exception("Slot not found");

            if (slot.IsBooked)
            {
                throw new Exception("Cannot delete booked slot");
            }

            _context.Slots.Remove(slot);
            await _context.SaveChangesAsync();
        }
    }
}
