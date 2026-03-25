using Microsoft.EntityFrameworkCore;
using ProjectAPI.Data;
using ProjectAPI.DTOs;
using ProjectAPI.Models;
using ProjectAPI.Services.Interfaces;

namespace ProjectAPI.Services
{
    public class ConferenceRoomService : IConferenceRoomService
    {
        private readonly AppDbContext _context;

        public ConferenceRoomService(AppDbContext context)
        {
            _context = context;
        }

        public List<ConferenceRoomDto> GetAllRooms()
        {
            return _context
                .ConferenceRooms.Select(r => new ConferenceRoomDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Capacity = r.Capacity,
                })
                .ToList();
        }

        public List<ConferenceRoomDto> GetAvailableRooms(
            DateTime date,
            TimeOnly startTime,
            TimeOnly endTime,
            int peopleCount
        )
        {
            var dateOnly = DateOnly.FromDateTime(date);

            var rooms = _context
                .ConferenceRooms.Where(r => r.Capacity >= peopleCount)
                .ToList();

            var bookedRoomIds = _context
                .Bookings.Where(b =>
                    b.Date == dateOnly && startTime < b.EndTime && endTime > b.StartTime
                )
                .Select(b => b.ConferenceRoomId)
                .Distinct()
                .ToList();

            return rooms
                .Where(r => !bookedRoomIds.Contains(r.Id))
                .Select(r => new ConferenceRoomDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    Capacity = r.Capacity,
                })
                .ToList();
        }

        public void AddConferenceRoom(ConferenceRoomDto dto)
        {
            var room = new ConferenceRoom
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Capacity = dto.Capacity,
            };

            _context.ConferenceRooms.Add(room);
            _context.SaveChanges();
        }

        public void DeleteConferenceRoom(Guid roomId)
        {
            var room = _context.ConferenceRooms.Find(roomId);
            if (room != null)
            {
                _context.ConferenceRooms.Remove(room);
                _context.SaveChanges();
            }
        }
    }
}
