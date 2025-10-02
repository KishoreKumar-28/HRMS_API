using HRMS_Domain.Models.DTOs.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Event
{
    public interface IEventTemplateService
    {
        Task<int> AddEventTemplateAsync(EventTemplateDto dto, CancellationToken ct = default);
        Task UpdateEventTemplateAsync(EventTemplateDto dto, CancellationToken ct = default);
        Task<IEnumerable<EventTemplateGetDto>> GetEventTemplatesAsync(Guid companyId, short eventsOptionId, int? templateId = null, CancellationToken ct = default);
        Task DeleteEventTemplateAsync(Guid companyId, int templateId, int userId, CancellationToken ct = default);
    }
}
