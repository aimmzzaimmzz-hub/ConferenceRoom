using System;

namespace ProjectAPI.Models;

public class MaintenanceSlot
{
    public Guid Id { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}
