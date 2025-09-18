using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Event;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.Audit
{
    public sealed class EventAuditLogRepository : IEventAuditLogRepo
    {
        private readonly HRMSDbContext _db;
        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public EventAuditLogRepository(HRMSDbContext db) => _db = db;

        public async Task<long> AddAsync(EventAuditLog log, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(log.EntityType))
                throw new ArgumentException("EntityType is required.");
            if (log.EntityId <= 0)
                throw new ArgumentException("EntityId must be greater than zero.");
            if (string.IsNullOrWhiteSpace(log.Action))
                throw new ArgumentException("Action is required.");
            if (log.UserId <= 0)
                throw new ArgumentException("UserId must be greater than zero.");

            log.CreatedAt = DateTime.UtcNow;

            _db.Set<EventAuditLog>().Add(log);
            await _db.SaveChangesAsync(ct);

            return log.AuditId;
        }

        public async Task<IEnumerable<EventAuditLog>> GetLogsByEntity(string entityType, int entityId, CancellationToken ct = default)
        {
            return await _db.Set<EventAuditLog>()
                .Where(x => x.EntityType == entityType && x.EntityId == entityId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<IEnumerable<EventAuditLog>> GetLogsByUser(int userId, CancellationToken ct = default)
        {
            return await _db.Set<EventAuditLog>()
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(ct);
        }
    }
}
