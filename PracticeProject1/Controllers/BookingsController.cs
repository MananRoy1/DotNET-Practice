using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PracticeProject1.DTOs.Booking;
using PracticeProject1.Services;

namespace PracticeProject1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly BookingService _bookingService;

        public BookingsController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateBooking(CreateBookingDto dto)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var booking = await _bookingService.CreateBooking(userId, dto);
            return Ok(booking);
        }

        [Authorize]
        [HttpGet("my")]
        public async Task<IActionResult> MyBookings()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var bookings = await _bookingService.GetUserBookings(userId);
            return Ok(bookings);
        }

        [Authorize]
        [HttpPut("cancel/{id}")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            await _bookingService.CancelBooking(id);
            return Ok("Booking cancelled");
        }
    }
}
