using HRMS_Domain.Models.DTOs.Events;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Event
{
    public interface IEventRepo
    {
        Task AddEvent(HRMS_Domain.Models.Entity.Event entity, CancellationToken cancellationToken = default);
        Task UpdateEvent(HRMS_Domain.Models.Entity.Event entity, CancellationToken cancellationToken = default);
        Task<HRMS_Domain.Models.Entity.Event?> GetEventById(int eventId, CancellationToken cancellationToken = default);
        Task<IEnumerable<HRMS_Domain.Models.Entity.Event>> GetAllEvents(
             Guid? companyIdToFetch, bool? isActive, string? title, short? branchIdToFetch, int? createdByUserId, CancellationToken cancellationToken = default);
        Task DeleteEvent(int eventId, CancellationToken cancellationToken = default);

        //Events what's new 
        Task<List<VwWhatsNew>> GetEventsByCompanyAndBranchAsync(Guid companyId, short branchId, CancellationToken ct = default);

        Task<VwWhatsNew?> GetEventByUserAsync(int userId, string section, Guid companyId, CancellationToken ct = default);

        Task<List<WhatsNewLeaveReportDto>> GetLeaveReportByUserAsync(int userId, CancellationToken ct = default);
    }
}
