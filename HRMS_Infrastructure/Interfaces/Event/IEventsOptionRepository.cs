using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Event
{
    public interface IEventsOptionRepository
    {
        Task AddAsync(EventsOption option, CancellationToken ct = default);
        Task UpdateAsync(EventsOption option, CancellationToken ct = default);

        Task<EventsOption?> GetByIdAsync(short id, Guid companyId, CancellationToken ct = default);
        Task<List<EventsOption>> GetAllAsync(Guid companyId, CancellationToken ct = default);
        Task DeleteAsync(EventsOption option, CancellationToken ct = default);
    }
}
