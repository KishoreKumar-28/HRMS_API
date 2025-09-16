using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Audit
{
    public interface IAuditRepository
    {
        /// <summary>
        /// Serializes old/new objects and writes a row into Reason table.
        /// </summary>
        Task<long> AddAsync(
            string tableName,
            string recordId,
            object? oldValue,
            object? newValue,
            string reasonText,
            int editedBy,
            CancellationToken ct = default);

        Task<string> GetAuditLogInfo(long auditId, CancellationToken ct = default);
        Task<IEnumerable<AuditLog>> GetAuditLogs(IEnumerable<long> ids, CancellationToken ct);
    }
}
