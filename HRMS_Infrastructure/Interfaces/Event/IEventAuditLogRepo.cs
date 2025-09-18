using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Event
{
    public interface IEventAuditLogRepo
    {
       
        Task<long> AddAsync(EventAuditLog log, CancellationToken ct = default);
        Task<IEnumerable<EventAuditLog>> GetLogsByEntity(string entityType, int entityId, CancellationToken ct = default);
        Task<IEnumerable<EventAuditLog>> GetLogsByUser(int userId, CancellationToken ct = default);
    }

}
