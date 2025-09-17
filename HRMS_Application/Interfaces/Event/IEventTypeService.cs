using HRMS_Domain.Models.DTOs.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Event
{
    public interface IEventTypeService
    {
        Task<short> CreateEventType(EventTypeDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateEventType(short id, EventTypeDto dto, int userId, CancellationToken cancellationToken = default);
        Task<EventTypeDto?> GetEventTypeById(short id, CancellationToken cancellationToken = default);
        Task<IEnumerable<EventTypeDto>> GetAllEventTypes(Guid companyId, CancellationToken cancellationToken = default);
        Task DeleteEventType(short id, int userId, CancellationToken cancellationToken = default);
    }
}
