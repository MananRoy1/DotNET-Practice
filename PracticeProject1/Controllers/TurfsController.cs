using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PracticeProject1.DTOs.Turf;
using PracticeProject1.Services;

namespace PracticeProject1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurfsController : ControllerBase
    {
        private readonly TurfService _turfService;

        public TurfsController(TurfService turfService)
        {
            _turfService = turfService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTurfs()
        {
            var turfs = await _turfService.GetAllTurfs();
            return Ok(turfs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTurf(Guid id)
        {
            var turf = await _turfService.GetTurfById(id);
            if (turf == null)
                return NotFound();
            return Ok(turf);
        }

        [Authorize(Roles = "Owner")]
        [HttpPost]
        public async Task<IActionResult> CreateTurf(CreateTurfDto dto)
        {
            var OwnerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var turf = await _turfService.CreateTurf(OwnerId, dto);

            return Ok(turf);
        }

        [Authorize(Roles = "Owner")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTurf(Guid id, UpdateTurfDto dto)
        {
            await _turfService.UpdateTurf(id, dto);
            return Ok();
        }

        [Authorize(Roles = "Owner")]
        [HttpPut("{id}")]
        public async Task<IActionResult> DeleteTurf(Guid id)
        {
            await _turfService.DeleteTurf(id);
            return Ok();
        }

        // filtering and searching
        [HttpGet("search")]
        public async Task<IActionResult> SearchTurfs([FromQuery] TurfQueryDto query)
        {
            var turfs = await _turfService.SearchTurfs(query);
            return Ok(turfs);
        }
    }
}
