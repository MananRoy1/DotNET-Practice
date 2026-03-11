using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PracticeProject1.DTOs.Review;
using PracticeProject1.Models;
using PracticeProject1.Services;

namespace PracticeProject1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly ReviewService _reviewService;

        public ReviewsController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddReview(CreateReviewDto dto)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            await _reviewService.AddReview(userId, dto);
            return Ok("Review added");
        }

        [HttpGet("{turfId}")]
        public async Task<IActionResult> GetReviews(Guid turfId)
        {
            var reviews = await _reviewService.GetTurfReviews(turfId);
            return Ok(reviews);
        }
    }
}
