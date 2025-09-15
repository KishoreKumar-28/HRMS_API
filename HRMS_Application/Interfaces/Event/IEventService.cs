using HRMS_Domain.Models.DTOs.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Event
{
    public interface IEventService
    {
        Task<int> CreateEvent(EventDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateEvent(int eventId, EventDto dto, int userId, CancellationToken cancellationToken = default);
        Task<EventDto?> GetEventById(int eventId, CancellationToken cancellationToken = default);
        Task<IEnumerable<EventDto>> GetAllEvents(CancellationToken cancellationToken = default);
        Task DeleteEvent(int eventId, int userId, CancellationToken cancellationToken = default);
    }
}
