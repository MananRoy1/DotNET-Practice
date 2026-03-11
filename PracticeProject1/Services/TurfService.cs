using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PracticeProject1.Data;
using PracticeProject1.DTOs.Turf;
using PracticeProject1.Helpers;
using PracticeProject1.Models;

namespace PracticeProject1.Services
{
    public class TurfService
    {
        private readonly AppDbContext _context;

        public TurfService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Turf> CreateTurf(Guid ownerId, CreateTurfDto dto)
        {
            var turf = new Turf
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Location = dto.Location,
                Description = dto.Description,
                PricePerHour = dto.PricePerHour,
                ImageUrl = dto.ImageUrl,
                OwnerId = ownerId,
            };
            _context.Turfs.Add(turf);
            await _context.SaveChangesAsync();

            return turf;
        }

        public async Task<List<TurfResponseDto>> GetAllTurfs()
        {
            return await _context
                .Turfs.Select(t => new TurfResponseDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Location = t.Location,
                    PricePerHour = t.PricePerHour,
                    ImageUrl = t.ImageUrl,
                    Rating = t.Reviews.Any() ? t.Reviews.Average(r => r.Rating) : 0,
                })
                .ToListAsync();
        }

        public async Task<Turf?> GetTurfById(Guid id)
        {
            return await _context
                .Turfs.Include(t => t.Reviews)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task UpdateTurf(Guid id, UpdateTurfDto dto)
        {
            var turf = await _context.Turfs.FindAsync(id);

            if (turf == null)
                throw new Exception("Turf not found");

            turf.Name = dto.Name;
            turf.Location = dto.Location;
            turf.Description = dto.Description;
            turf.PricePerHour = dto.PricePerHour;
            turf.ImageUrl = dto.ImageUrl;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteTurf(Guid id)
        {
            var turf = await _context.Turfs.FindAsync(id);

            if (turf == null)
                throw new Exception("Turf not found");

            _context.Turfs.Remove(turf);
            await _context.SaveChangesAsync();
        }

        // Pagination and search
        public async Task<PagedResult<TurfResponseDto>> SearchTurfs(TurfQueryDto query)
        {
            var turfs = _context.Turfs.Include(t => t.Reviews).AsQueryable();

            //Location filter
            if (!string.IsNullOrEmpty(query.Location))
            {
                turfs = turfs.Where(t => t.Location.ToLower().Contains(query.Location));
            }

            //Min price filter
            if (query.MinPrice.HasValue)
            {
                turfs = turfs.Where(t => t.PricePerHour >= query.MinPrice);
            }

            //Max price filter
            if (query.MaxPrice.HasValue)
            {
                turfs = turfs.Where(t => t.PricePerHour <= query.MaxPrice);
            }

            //rating filter
            if (query.Rating.HasValue)
            {
                turfs = turfs.Where(t =>
                    t.Reviews.Any() && t.Reviews.Average(r => r.Rating) >= query.Rating
                );
            }

            var TotalRecords = await turfs.CountAsync();

            var data = await turfs
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(t => new TurfResponseDto
                {
                    Id = t.Id,
                    Name = t.Name,
                    Location = t.Location,
                    PricePerHour = t.PricePerHour,
                    ImageUrl = t.ImageUrl,
                    Rating = t.Reviews.Any() ? t.Reviews.Average(r => r.Rating) : 0,
                })
                .ToListAsync();

            return new PagedResult<TurfResponseDto>
            {
                Page = query.Page,
                PageSize = query.PageSize,
                TotalRecords = TotalRecords,
                Data = data,
            };
        }
    }
}
