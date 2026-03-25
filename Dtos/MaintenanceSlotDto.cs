using System;

namespace ProjectAPI.DTOs;

public class MaintenanceSlotDto
{
    public Guid Id { get; set; }          
    public TimeOnly StartTime { get; set; }  
    public TimeOnly EndTime { get; set; }    
}
