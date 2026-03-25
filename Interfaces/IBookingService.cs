using ProjectAPI.DTOs;

namespace ProjectAPI.ServicesInterfaces;

public interface IBookingService
{
    BookingResponseDto BookRoom(BookRoomRequestDto request);
    List<BookingResponseDto> GetAllBookings();
    void DeleteBooking(Guid bookingId);

    bool IsRoomAvailable(Guid roomId, DateTime date, TimeSpan startTime, TimeSpan endTime);   
    List<ConferenceRoomDto> GetAvailableRooms(DateTime date, TimeSpan startTime, TimeSpan endTime, int peopleCount);
    List<MaintenanceSlotDto> GetAllSlots();
    List<ConferenceRoomDto> GetAllRooms();
    void PostBooking(BookRoomRequestDto request);
    void UpdateBooking(Guid bookingId, UpdateBookingRequestDto request);

}
