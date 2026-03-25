using ProjectAPI.Data;                            
using ProjectAPI.DTOs;                             
using ProjectAPI.Models;                           
using ProjectAPI.Services.Interfaces; 

namespace ProjectAPI.Services;

public class MaintenanceSlotService : IMaintenanceSlotService
{
    private readonly AppDbContext _context;

    public MaintenanceSlotService(AppDbContext context)
    {
        _context = context;
    }

    public List<MaintenanceSlotDto> GetAllSlots()
    {
        var slots = _context.MaintenanceSlots
            .OrderBy(s => s.StartTime)
            .ToList();

        return slots.Select(s => new MaintenanceSlotDto
        {
            Id = s.Id,
            StartTime = s.StartTime,
            EndTime = s.EndTime
        }).ToList();

    }
    public void AddMaintenanceSlot(MaintenanceSlotDto slotDto)
    {     
        var slot = new MaintenanceSlot
        {
            Id = Guid.NewGuid(),
            StartTime = slotDto.StartTime,
            EndTime = slotDto.EndTime
        };

        _context.MaintenanceSlots.Add(slot);
        _context.SaveChanges();
    }

    public void DeleteMaintenanceSlot(Guid slotId)
    {
        var slot = _context.MaintenanceSlots.Find(slotId);
        if (slot != null)
        {
            _context.MaintenanceSlots.Remove(slot);
            _context.SaveChanges();
        }
    }
}
