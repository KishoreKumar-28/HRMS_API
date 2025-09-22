using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Event
{
    public interface IEventTypeRepo
    {
        Task<short> AddAsync(EventType entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(EventType entity, CancellationToken cancellationToken = default);
        Task<EventType?> GetByIdAsync(short id, CancellationToken cancellationToken = default);
        Task<IEnumerable<EventType>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default);
        Task DeleteAsync(EventType entity, CancellationToken cancellationToken = default);
    }
}
