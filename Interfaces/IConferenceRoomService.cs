using ProjectAPI.DTOs;
using System;
using System.Collections.Generic;

namespace ProjectAPI.Services.Interfaces
{
    public interface IConferenceRoomService
    {
        List<ConferenceRoomDto> GetAllRooms();

        List<ConferenceRoomDto> GetAvailableRooms(
            DateTime date,
            TimeOnly startTime,
            TimeOnly endTime,
            int peopleCount
        );

        void AddConferenceRoom(ConferenceRoomDto roomDto);
        void DeleteConferenceRoom(Guid roomId);
    }
}
