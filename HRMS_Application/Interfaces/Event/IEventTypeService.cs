using HRMS_Domain.Models.DTOs.Events;

namespace HRMS_Application.Interfaces.Event
{
    public interface IEventTypeService
    {
        Task<short> CreateEventType(EventTypeDto dto, int userId, Guid companyId, CancellationToken cancellationToken = default);
        Task UpdateEventType(short id, EventTypeDto dto, int userId, Guid companyId, CancellationToken cancellationToken = default);
        Task<EventTypeDto?> GetEventTypeById(short id, Guid companyId, CancellationToken cancellationToken = default);
        Task<IEnumerable<EventTypeDto>> GetAllEventTypes(Guid companyId, CancellationToken cancellationToken = default);
        Task DeleteEventType(short id, int userId, Guid companyId, CancellationToken cancellationToken = default);
    }
}
