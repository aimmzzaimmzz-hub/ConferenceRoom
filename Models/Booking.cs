using System;

namespace ProjectAPI.Models;

public class Booking
{
    public Guid Id { get; set; }

    public Guid ConferenceRoomId { get; set; }
    public ConferenceRoom ConferenceRoom { get; set; } = null!;

    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int PeopleCount { get; set; }
}
