using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PracticeProject1.Services;

namespace PracticeProject1.Controllers
{
    [ApiController]
    [Route("api/owner")]
    [Authorize(Roles = "Owner")]
    public class OwnerController : ControllerBase
    {
        private readonly OwnerService _ownerService;

        public OwnerController(OwnerService ownerService)
        {
            _ownerService = ownerService;
        }

        [HttpGet("turfs")]
        public async Task<IActionResult> GetMyTurfs()
        {
            var ownerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var result = await _ownerService.GetOwnerTurfs(ownerId);

            return Ok(result);
        }

        [HttpGet("bookings")]
        public async Task<IActionResult> GetBookings()
        {
            var ownerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var result = await _ownerService.GetOwnerBookings(ownerId);

            return Ok(result);
        }

        [HttpGet("revenue")]
        public async Task<IActionResult> GetRevenue()
        {
            var ownerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var revenue = await _ownerService.GetOwnerRevenue(ownerId);

            return Ok(new { revenue });
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var ownerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var stats = await _ownerService.GetOwnerStats(ownerId);

            return Ok(stats);
        }
    }
}
