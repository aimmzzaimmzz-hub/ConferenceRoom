using Microsoft.EntityFrameworkCore;
using ProjectAPI.Data;
using ProjectAPI.DTOs;
using ProjectAPI.Models;
using ProjectAPI.ServicesInterfaces;

namespace ProjectAPI.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _context;

    public BookingService(AppDbContext context)
    {
        _context = context;
    }

    public BookingResponseDto BookRoom(BookRoomRequestDto request)
    {
        // RULE 1 – Only current date allowed
        if (request.Date != DateOnly.FromDateTime(DateTime.Now))
            throw new InvalidOperationException("Booking allowed only for today.");

        // RULE 2 – People count validation
        if (request.PeopleCount <= 1)
            throw new InvalidOperationException("At least 2 people required.");

        // RULE 3 – Maintenance time check
        var maintenanceOverlap = _context.MaintenanceSlots.Any(m =>
            request.StartTime < m.EndTime &&
            request.EndTime > m.StartTime
        );

        if (maintenanceOverlap)
            throw new InvalidOperationException("Booking overlaps maintenance time.");

        // RULE 4 – Get optimal room (smallest that fits)
        var potentialRooms = _context.ConferenceRooms
            .Where(r => r.Capacity >= request.PeopleCount)
            .OrderBy(r => r.Capacity)
            .ToList();

        if (!potentialRooms.Any())
            throw new InvalidOperationException("No room available with sufficient capacity.");

        var potentialRoomIds = potentialRooms.Select(r => r.Id).ToList();

        var bookedRoomIds = _context.Bookings
            .Where(b => potentialRoomIds.Contains(b.ConferenceRoomId) &&
                        b.Date == request.Date &&
                        request.StartTime < b.EndTime &&
                        request.EndTime > b.StartTime)
            .Select(b => b.ConferenceRoomId)
            .Distinct()
            .ToList();

        var availableRoom = potentialRooms.FirstOrDefault(r => !bookedRoomIds.Contains(r.Id));

        if (availableRoom != null)
        {
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                ConferenceRoomId = availableRoom.Id,
                Date = request.Date,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                PeopleCount = request.PeopleCount
            };

            _context.Bookings.Add(booking);
            _context.SaveChanges();

            return new BookingResponseDto
            {
                BookingId = booking.Id,
                RoomId = availableRoom.Id,
                RoomName = availableRoom.Name,
                Date = booking.Date,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                PeopleCount = booking.PeopleCount
            };
        }

        throw new InvalidOperationException("No room available for this time slot.");
    }

    public List<BookingResponseDto> GetAllBookings()
    {
        var bookings = _context.Bookings
            .Include(b => b.ConferenceRoom)
            .ToList();

        return bookings.Select(b => new BookingResponseDto
        {
            BookingId = b.Id,
            RoomId = b.ConferenceRoomId,
            RoomName = b.ConferenceRoom?.Name ?? "Unknown",
            Date = b.Date,
            StartTime = b.StartTime,
            EndTime = b.EndTime,
            PeopleCount = b.PeopleCount
        }).ToList();
    }

    public void DeleteBooking(Guid bookingId)
    {
        var booking = _context.Bookings.Find(bookingId);
        if (booking == null)
            throw new InvalidOperationException("Booking not found.");

        _context.Bookings.Remove(booking);
        _context.SaveChanges();
    }

    public bool IsRoomAvailable(Guid roomId, DateTime date, TimeSpan startTime, TimeSpan endTime)
    {
        var room = _context.ConferenceRooms.Find(roomId);
        if (room == null)
            throw new Exception("Room not found.");

        return _context.Bookings.Any(b =>
            b.ConferenceRoomId == roomId &&
            b.Date == DateOnly.FromDateTime(date) &&
            TimeOnly.FromTimeSpan(startTime) < b.EndTime &&
            TimeOnly.FromTimeSpan(endTime) > b.StartTime
        );
    }

    public void UpdateBooking(Guid bookingId, UpdateBookingRequestDto request)
    {
        var booking = _context.Bookings
            .Include(b => b.ConferenceRoom)
            .FirstOrDefault(b => b.Id == bookingId);

        if (booking == null)
            throw new InvalidOperationException("Booking not found.");

        try
        {
            Guid roomId = request.RoomId;
            int peopleCount = request.PeopleCount;
            string? startTimeStr = request.StartTime;
            string? endTimeStr = request.EndTime;
            string? roomName = request.RoomName;

            // If roomId is empty but roomName is provided, try to find the room by name
            if (roomId == Guid.Empty && !string.IsNullOrWhiteSpace(roomName))
            {
                var room = _context.ConferenceRooms.FirstOrDefault(r => r.Name == roomName);
                if (room != null) roomId = room.Id;
            }

            if (roomId == Guid.Empty)
                throw new InvalidOperationException("Valid room ID required");

            if (peopleCount <= 1)
                throw new InvalidOperationException("At least 2 people required");

            if (string.IsNullOrWhiteSpace(startTimeStr) || string.IsNullOrWhiteSpace(endTimeStr))
                throw new InvalidOperationException("Start and end times are required");

            if (!TimeOnly.TryParse(startTimeStr, out var newStartTime))
                throw new InvalidOperationException("Invalid start time format");

            if (!TimeOnly.TryParse(endTimeStr, out var newEndTime))
                throw new InvalidOperationException("Invalid end time format");

            if (newStartTime >= newEndTime)
                throw new InvalidOperationException("Start time must be before end time");

            if (newStartTime.Minute % 15 != 0 || newEndTime.Minute % 15 != 0)
                throw new InvalidOperationException("Times must be in 15-minute intervals");

            var maintenanceOverlap = _context.MaintenanceSlots.Any(m =>
                newStartTime < m.EndTime && newEndTime > m.StartTime
            );

            if (maintenanceOverlap)
                throw new InvalidOperationException("Booking overlaps maintenance time");

            bool overlap = _context.Bookings.Any(b =>
                b.Id != bookingId &&
                b.ConferenceRoomId == roomId &&
                b.Date == booking.Date &&
                newStartTime < b.EndTime &&
                newEndTime > b.StartTime
            );

            if (overlap)
                throw new InvalidOperationException("Room already booked for this time.");

            booking.ConferenceRoomId = roomId;
            booking.PeopleCount = peopleCount;
            booking.StartTime = newStartTime;
            booking.EndTime = newEndTime;

            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Update failed: {ex.Message}", ex);
        }
    }

    public List<ConferenceRoomDto> GetAvailableRooms(DateTime date, TimeSpan startTime, TimeSpan endTime, int peopleCount)
    {
        var rooms = _context.ConferenceRooms
            .Where(r => r.Capacity >= peopleCount)
            .ToList();

        var availableRooms = new List<ConferenceRoomDto>();

        foreach (var room in rooms)
        {
            bool isBooked = _context.Bookings.Any(b =>
                b.ConferenceRoomId == room.Id &&
                b.Date == DateOnly.FromDateTime(date) &&
                TimeOnly.FromTimeSpan(startTime) < b.EndTime &&
                TimeOnly.FromTimeSpan(endTime) > b.StartTime
            );

            if (!isBooked)
            {
                availableRooms.Add(new ConferenceRoomDto
                {
                    Id = room.Id,
                    Name = room.Name,
                    Capacity = room.Capacity
                });
            }
        }

        return availableRooms; // ← was Task.FromResult(availableRooms), wrong return type
    }

    public List<MaintenanceSlotDto> GetAllSlots() // ← was Task<List<MaintenanceSlotDto>>
    {
        return _context.MaintenanceSlots
            .OrderBy(s => s.StartTime)
            .Select(s => new MaintenanceSlotDto
            {
                Id = s.Id,
                StartTime = s.StartTime,
                EndTime = s.EndTime
            }).ToList();
    }

    public List<ConferenceRoomDto> GetAllRooms() // ← was Task<List<ConferenceRoomDto>>
    {
        return _context.ConferenceRooms
            .Select(r => new ConferenceRoomDto
            {
                Id = r.Id,
                Name = r.Name,
                Capacity = r.Capacity
            }).ToList();
    }

    public void PostBooking(BookRoomRequestDto request) // ← was Task
    {
        throw new NotImplementedException();
    }
}