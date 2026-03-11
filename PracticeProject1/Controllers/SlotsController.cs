using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PracticeProject1.DTOs.Slot;
using PracticeProject1.Models;
using PracticeProject1.Services;

namespace PracticeProject1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SlotsController : ControllerBase
    {
        private readonly SlotService _slotService;

        public SlotsController(SlotService slotService)
        {
            _slotService = slotService;
        }

        [Authorize(Roles = "Owner")]
        [HttpPost]
        public async Task<IActionResult> CreateSlot(CreateSlotDto dto)
        {
            await _slotService.CreateSlot(dto);
            return Ok("Slot created");
        }

        [HttpGet]
        public async Task<IActionResult> GetSlots(Guid turfId, DateOnly date)
        {
            var slots = await _slotService.GetAllSlots(turfId, date);
            return Ok(slots);
        }

        [Authorize(Roles = "Owner")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSlot(Guid id)
        {
            await _slotService.DeleteSlot(id);
            return Ok("Slot deleted");
        }
    }
}
