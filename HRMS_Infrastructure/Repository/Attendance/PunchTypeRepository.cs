using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class PunchTypeRepository : IPunchTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _auditRepo;
        public PunchTypeRepository(HRMSDbContext db, IAuditRepository auditRepo)
        {
            _db = db;
            _auditRepo = auditRepo;
        }

        public async Task<(IReadOnlyList<PunchTypeMaster> Items, int TotalCount)> ListAsync(
            bool? isActive, string? q, int page, int pageSize, CancellationToken ct = default)
        {
            if (page <= 0) throw new ArgumentOutOfRangeException(nameof(page), "Page number must be greater than zero.");
            if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than zero.");

            var query = _db.PunchTypeMasters.AsNoTracking();

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => EF.Functions.ILike(x.PunchTypeName, $"%{q.Trim()}%"));

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.PunchTypeName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public Task<PunchTypeMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.PunchTypeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.PunchTypeId == id, ct);

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
        {
            var upper = name.Trim().ToUpperInvariant();
            return await _db.PunchTypeMasters.AsNoTracking()
                .AnyAsync(x => x.IsActive && x.PunchTypeName.ToUpper() == upper &&
                               (!excludeId.HasValue || x.PunchTypeId != excludeId), ct);
        }

        public async Task<PunchTypeMaster> CreateAsync(PunchTypeMaster entity, string reason, int createdBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.PunchTypeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("PunchTypeMaster", entity.PunchTypeId.ToString(), null, entity, reason, createdBy, ct);
            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<PunchTypeMaster> UpdateAsync(
            PunchTypeMaster entity,
            object oldSnapshot,
            string reason,
            int editedBy,
            CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var tracked = _db.ChangeTracker.Entries<PunchTypeMaster>()
                     .FirstOrDefault(e => e.Entity.PunchTypeId == entity.PunchTypeId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            var dbEntity = await _db.PunchTypeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PunchTypeId == entity.PunchTypeId, ct)
                ?? throw new InvalidOperationException("Record not found.");

            dbEntity.PunchTypeName = entity.PunchTypeName;
            dbEntity.PunchTypeCode = entity.PunchTypeCode;
            dbEntity.EditedBy = editedBy;
            dbEntity.EditedAt = DateTime.UtcNow;
            dbEntity.IsActive = entity.IsActive;

            _db.Entry(dbEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync("PunchTypeMaster",
                dbEntity.PunchTypeId.ToString(),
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
            var e = await _db.PunchTypeMasters.FindAsync(new object[] { id }, ct)
                    ?? throw new InvalidOperationException("Record not found.");
            var old = new { e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("PunchTypeMaster", e.PunchTypeId.ToString(), old, e, reason, editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
