using Microsoft.AspNetCore.Mvc;
using ProjectAPI.ServicesInterfaces;
using ProjectAPI.DTOs;

namespace ProjectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingsController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        /// <summary>
        /// Book a conference room
        /// </summary>
        [HttpPost("book")]
        public IActionResult BookRoom([FromBody] BookRoomRequestDto request)
        {
            var result = _bookingService.BookRoom(request);
            return Ok(result);
        }

        /// <summary>
        /// Get all bookings
        /// </summary>
        [HttpGet]
        public IActionResult GetBookings()
        {
            var result = _bookingService.GetAllBookings();
            return Ok(result);
        }

        /// <summary>
        /// Delete a booking by ID
        /// </summary>
        [HttpDelete("{id}")]
        public IActionResult DeleteBooking(Guid id)
        {
            _bookingService.DeleteBooking(id);
            return NoContent();
        }
        
        /// <summary>
        /// Update a booking by ID
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult UpdateBooking(Guid id, [FromBody] UpdateBookingRequestDto request)
        {
            _bookingService.UpdateBooking(id, request);
            return NoContent();
        }

    }
}
