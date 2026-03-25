using ProjectAPI.DTOs;
using System;
using System.Collections.Generic;

namespace ProjectAPI.Services.Interfaces;

public interface IMaintenanceSlotService
{
    List<MaintenanceSlotDto> GetAllSlots();
    void AddMaintenanceSlot(MaintenanceSlotDto slotDto);
    void DeleteMaintenanceSlot(Guid slotId);
}
