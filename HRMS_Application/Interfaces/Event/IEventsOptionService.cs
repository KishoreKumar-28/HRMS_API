using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Event
{
    public interface IEventsOptionService
    {
        Task AddEventsOptionAsync(string eventOptionName, int userId, CancellationToken ct = default);
        Task UpdateEventsOptionAsync( short eventsOptionsId, string eventOptionName, string reasonToEdit, int userId, CancellationToken ct = default);
        Task<IEnumerable<EventsOptionGetDto>> GetEventsOptionsAsync(short? eventsOptionsId = null, CancellationToken ct = default);
        Task DeleteEventsOptionAsync(short eventsOptionId, int userId, string reason, CancellationToken ct = default);
    }
}

