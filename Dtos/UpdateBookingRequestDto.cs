using System.Text.Json.Serialization;

namespace ProjectAPI.DTOs;

public class UpdateBookingRequestDto
{
    [JsonPropertyName("roomId")]
    public Guid RoomId { get; set; }

    [JsonPropertyName("peopleCount")]
    public int PeopleCount { get; set; }

    [JsonPropertyName("startTime")]
    public string? StartTime { get; set; }

    [JsonPropertyName("endTime")]
    public string? EndTime { get; set; }

    [JsonPropertyName("roomName")]
    public string? RoomName { get; set; }
    
}
