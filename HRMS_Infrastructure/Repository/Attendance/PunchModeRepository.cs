using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class PunchModeRepository : IPunchModeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _auditRepo;

        public PunchModeRepository(HRMSDbContext db, IAuditRepository auditRepo)
        {
            _db = db;
            _auditRepo = auditRepo;
        }

        public async Task<(IReadOnlyList<PunchModeMaster> Items, int TotalCount)> ListAsync(
            bool? isActive, string? q, int page, int pageSize, CancellationToken ct = default)
        {
            if (page <= 0) throw new ArgumentOutOfRangeException(nameof(page));
            if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));

            var query = _db.PunchModeMasters.AsNoTracking();

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => EF.Functions.ILike(x.PunchModeName, $"%{q.Trim()}%"));

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.PunchModeName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public Task<PunchModeMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.PunchModeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.PunchModeId == id, ct);

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
        {
            var upper = name.Trim().ToUpperInvariant();
            return await _db.PunchModeMasters.AsNoTracking()
                .AnyAsync(x => x.IsActive && x.PunchModeName.ToUpper() == upper &&
                               (!excludeId.HasValue || x.PunchModeId != excludeId), ct);
        }

        public async Task<PunchModeMaster> CreateAsync(PunchModeMaster entity, string reason, int createdBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.PunchModeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("PunchModeMaster", entity.PunchModeId.ToString(), null, entity, reason, createdBy, ct);
            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<PunchModeMaster> UpdateAsync(
            PunchModeMaster entity,
            object oldSnapshot,
            string reason,
            int editedBy,
            CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var tracked = _db.ChangeTracker.Entries<PunchModeMaster>()
                   .FirstOrDefault(e => e.Entity.PunchModeId == entity.PunchModeId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            var dbEntity = await _db.PunchModeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PunchModeId == entity.PunchModeId, ct)
                ?? throw new InvalidOperationException("Record not found.");

            dbEntity.PunchModeName = entity.PunchModeName;
            dbEntity.PunchModeCode = entity.PunchModeCode;
            dbEntity.EditedBy = editedBy;
            dbEntity.EditedAt = DateTime.UtcNow;
            dbEntity.IsActive = entity.IsActive;

            _db.Entry(dbEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync("PunchModeMaster",
                dbEntity.PunchModeId.ToString(),
                oldSnapshot,
                dbEntity,
                reason,
                editedBy,
                ct);

            await tx.CommitAsync(ct);
            return dbEntity;
        }

        public async Task ActivateAsync(int id, bool active, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var e = await _db.PunchModeMasters.FindAsync(new object[] { id }, ct)
                    ?? throw new InvalidOperationException("Record not found.");
            var old = new { e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("PunchModeMaster", e.PunchModeId.ToString(), old, e, reason, editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
