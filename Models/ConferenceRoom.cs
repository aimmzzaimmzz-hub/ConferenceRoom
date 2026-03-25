using System;
using System.Collections.Generic;

namespace ProjectAPI.Models;

public class ConferenceRoom
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public int Capacity { get; set; }

    public List<Booking> Bookings { get; set; } = new();
}
