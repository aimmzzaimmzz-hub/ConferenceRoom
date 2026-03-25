using Microsoft.AspNetCore.Mvc;
using ProjectAPI.Services.Interfaces;
using ProjectAPI.DTOs;

namespace ProjectAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenanceSlotsController : ControllerBase
    {
        private readonly IMaintenanceSlotService _maintenanceService;

        public MaintenanceSlotsController(IMaintenanceSlotService maintenanceService)
        {
            _maintenanceService = maintenanceService;
        }

        /// <summary>
        /// Get all maintenance slots
        /// </summary>
        [HttpGet]
        public IActionResult GetAllSlots()
        {
            var slots = _maintenanceService.GetAllSlots();
            return Ok(slots);
        }

        [HttpPost]
        public IActionResult AddMaintenanceSlot([FromBody] MaintenanceSlotDto slotDto)
        {
            _maintenanceService.AddMaintenanceSlot(slotDto);
            return CreatedAtAction(nameof(GetAllSlots), null, slotDto);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteMaintenanceSlot(Guid id)
        {
            _maintenanceService.DeleteMaintenanceSlot(id);
            return NoContent();
        }
    }
}
