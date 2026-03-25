namespace ProjectAPI.DTOs;

public class BookingResponseDto
{
    public Guid BookingId { get; set; }
    public Guid RoomId { get; set; }
    public string RoomName { get; set; } = "";
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int PeopleCount { get; set; }
}
