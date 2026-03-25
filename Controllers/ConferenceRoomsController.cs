using Microsoft.AspNetCore.Mvc;
using ProjectAPI.DTOs;
using ProjectAPI.Services.Interfaces;

namespace ProjectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConferenceRoomsController : ControllerBase
    {
        private readonly IConferenceRoomService _roomService;

        public ConferenceRoomsController(IConferenceRoomService roomService)
        {
            _roomService = roomService;
        }

        /// <summary>
        /// Get all conference rooms
        /// </summary>
        [HttpGet]
        public IActionResult GetAllRooms()
        {
            var result = _roomService.GetAllRooms();
            return Ok(result);
        }

        /// <summary>
        /// Get available rooms in a time range
        /// </summary>
        [HttpGet("available")]
        public IActionResult GetAvailableRooms([FromQuery] DateTime date, [FromQuery] TimeSpan startTime, [FromQuery] TimeSpan endTime, [FromQuery] int peopleCount)
        {
            var result = _roomService.GetAvailableRooms(date, TimeOnly.FromTimeSpan(startTime), TimeOnly.FromTimeSpan(endTime), peopleCount);
            return Ok(result);
        }

        /// <summary>
        /// Add a new conference room
        /// </summary>
        [HttpPost]
        public IActionResult AddConferenceRoom([FromBody] ConferenceRoomDto roomDto)
        {
            // You can add validation here if needed
            if (roomDto == null)
            {
                return BadRequest("Invalid room data.");
            }

            _roomService.AddConferenceRoom(roomDto);
            return CreatedAtAction(nameof(GetAllRooms), new { id = roomDto.Id }, roomDto);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteConferenceRoom(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest("Invalid room ID.");
            }

            _roomService.DeleteConferenceRoom(id);
            return NoContent();
        }
    }
}
