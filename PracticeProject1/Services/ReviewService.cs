using Microsoft.EntityFrameworkCore;
using PracticeProject1.Data;
using PracticeProject1.DTOs.Review;
using PracticeProject1.Models;

namespace PracticeProject1.Services
{
    public class ReviewService
    {
        private readonly AppDbContext _context;

        public ReviewService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddReview(Guid userId, CreateReviewDto dto)
        {
            var bookingExists = await _context.Bookings.AnyAsync(b =>
                b.UserId == userId && b.TurfId == dto.TurfId
            );

            if (!bookingExists)
            {
                throw new InvalidOperationException("You can review only booked turfs");
            }

            var reviewExists = await _context.Reviews.AnyAsync(r =>
                r.UserId == userId && r.TurfId == dto.TurfId
            );

            if (reviewExists)
            {
                throw new InvalidOperationException("You have already reviewed this turf");
            }

            var review = new Review
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                TurfId = dto.TurfId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow,
            };
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ReviewResponseDto>> GetTurfReviews(Guid turfId)
        {
            return await _context
                .Reviews.Where(r => r.TurfId == turfId)
                .Include(r => r.User)
                .Select(r => new ReviewResponseDto
                {
                    UserName = r.User.Name,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt,
                })
                .ToListAsync();
        }
    }
}
