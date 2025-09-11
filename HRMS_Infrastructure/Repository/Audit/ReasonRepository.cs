using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Audit
{
    public sealed class ReasonRepository : IReasonRepository
    {
        private readonly HRMSDbContext _db;
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public ReasonRepository(HRMSDbContext db) => _db = db;

        public async Task AddAsync(string tableName, long recordId, object? oldValue, object? newValue, string reasonText, int editedBy, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(tableName)) throw new ArgumentException("tableName is required.");
            if (recordId <= 0) throw new ArgumentException("recordId must be greater than zero.");
            if (string.IsNullOrWhiteSpace(reasonText)) throw new ArgumentException("reasonText is required.");
            if (editedBy <= 0) throw new ArgumentException("editedBy must be greater than zero.");

            var reason = new AuditLog
            {
                TableName = tableName,
                RecordId = recordId,
                OldValue = oldValue is null ? null : JsonSerializer.Serialize(oldValue, JsonOpts),
                NewValue = newValue is null ? null : JsonSerializer.Serialize(newValue, JsonOpts),
                AuditInfo = reasonText.Trim(),
                EditBy = editedBy,
                EditedAt = DateTime.UtcNow
            };

            _db.Set<AuditLog>().Add(reason);
            await _db.SaveChangesAsync(ct);
        }
    }
}
