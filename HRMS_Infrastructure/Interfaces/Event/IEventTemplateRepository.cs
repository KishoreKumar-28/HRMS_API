using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Event
{
    public interface IEventTemplateRepository
    {
        Task AddAsync(EventTemplate template, CancellationToken ct = default);
        Task UpdateAsync(EventTemplate template, CancellationToken ct = default);
        Task<EventTemplate?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<EventTemplate>> GetAllAsync(Guid companyId, short eventsOptionId, CancellationToken ct = default);
        Task DeleteAsync(EventTemplate template, CancellationToken ct = default);
    }
}
