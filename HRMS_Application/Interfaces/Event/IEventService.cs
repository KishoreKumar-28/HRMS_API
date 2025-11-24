using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Event
{
    public interface IEventService
    {
        Task<List<int>> CreateEvent(CreateEventDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateEvent(int eventId, UpdateEventDto dto, int userId, CancellationToken cancellationToken = default);

        Task<EventResponseDto?> GetEventById(int eventId, CancellationToken cancellationToken = default);

        Task<IEnumerable<EventResponseDto>> GetAllEvents(bool? isActive, int userId, string? title, CancellationToken cancellationToken = default);

        Task DeleteEvent(int eventId, int userId, CancellationToken cancellationToken = default);

        //Events what's new
        Task<List<WhatsNewDto>> GetWhatsNewAsync(Guid companyId, short branchId, int loggedInUserId, CancellationToken ct = default);
        Task<WhatsNewDto?> GetWhatsNewByUserAsync(int userId, string section, Guid companyId, CancellationToken ct = default);

        Task<WhatsNewUserLeaveReportDto> GetUserLeaveReportAsync(int userId, CancellationToken ct = default);
    }
}
