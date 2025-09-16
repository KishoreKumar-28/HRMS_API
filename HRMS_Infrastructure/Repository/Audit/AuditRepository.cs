using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Audit
{
    public sealed class AuditRepository : IAuditRepository
    {
        private readonly HRMSDbContext _db;
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public AuditRepository(HRMSDbContext db) => _db = db;

        public async Task<long> AddAsync(string tableName, string recordId, object? oldValue, object? newValue, string reasonText, int editedBy, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(tableName)) throw new ArgumentException("tableName is required.");
            if (recordId == null) throw new ArgumentException("recordId is Empty.");
            if (string.IsNullOrWhiteSpace(reasonText)) throw new ArgumentException("reasonText is required.");
            if (editedBy <= 0) throw new ArgumentException("editedBy must be greater than zero.");

            var reason = new AuditLog
            {
                TableName = tableName,
                RecordId = recordId.ToString(),
                OldValue = oldValue is null ? null : JsonSerializer.Serialize(oldValue, JsonOpts),
                NewValue = newValue is null ? null : JsonSerializer.Serialize(newValue, JsonOpts),
                AuditInfo = reasonText.Trim(),
                EditBy = editedBy,
                EditedAt = DateTime.UtcNow
            };

            _db.Set<AuditLog>().Add(reason);
            await _db.SaveChangesAsync(ct);
            return reason.AuditId;
        }

        public async Task<string> GetAuditLogInfo(long auditId, CancellationToken ct = default)
        {
            
            var auditInfo = await _db.AuditLogs
                .Where(r => r.AuditId == auditId)
                .Select(r => r.AuditInfo)
                .FirstOrDefaultAsync(ct);

            return auditInfo ?? string.Empty; 
        }
        public async Task<IEnumerable<AuditLog>> GetAuditLogs(IEnumerable<long> ids, CancellationToken ct)
        {
            return await _db.AuditLogs
                .Where(a => ids.Contains(a.AuditId))
                .ToListAsync(ct);
        }
    }
}
