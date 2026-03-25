namespace ProjectAPI.DTOs;

public class BookRoomRequestDto
{
    public Guid RoomId { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public int PeopleCount { get; set; }
}
