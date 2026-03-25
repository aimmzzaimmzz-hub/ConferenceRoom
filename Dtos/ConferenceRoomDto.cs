using System;

namespace ProjectAPI.DTOs;

public class ConferenceRoomDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public int Capacity { get; set; }
}
