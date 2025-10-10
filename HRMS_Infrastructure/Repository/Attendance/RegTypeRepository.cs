using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class RegTypeRepository : IRegTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _auditRepo;

        public RegTypeRepository(HRMSDbContext db, IAuditRepository auditRepo)
        {
            _db = db;
            _auditRepo = auditRepo;
        }

        public async Task<(IReadOnlyList<RegularizationTypeMaster> Items, int TotalCount)> ListAsync(
            bool? isActive, string? q, int page, int pageSize, CancellationToken ct = default)
        {
            if (page <= 0) throw new ArgumentOutOfRangeException(nameof(page));
            if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));

            var query = _db.RegularizationTypeMasters.AsNoTracking();

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => EF.Functions.ILike(x.RegularizationTypeName, $"%{q.Trim()}%"));

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.RegularizationTypeName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public Task<RegularizationTypeMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.RegularizationTypeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.RegularizationTypeId == id, ct);

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
        {
            var upper = name.Trim().ToUpperInvariant();
            return await _db.RegularizationTypeMasters.AsNoTracking()
                .AnyAsync(x => x.IsActive && x.RegularizationTypeName.ToUpper() == upper &&
                               (!excludeId.HasValue || x.RegularizationTypeId != excludeId), ct);
        }

        public async Task<RegularizationTypeMaster> CreateAsync(RegularizationTypeMaster entity, string reason, int createdBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.RegularizationTypeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("RegularizationTypeMaster", entity.RegularizationTypeId.ToString(), null, entity, reason, createdBy, ct);
            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<RegularizationTypeMaster> UpdateAsync(
            RegularizationTypeMaster entity,
            object oldSnapshot,
            string reason,
            int editedBy,
            CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var tracked = _db.ChangeTracker.Entries<RegularizationTypeMaster>()
                 .FirstOrDefault(e => e.Entity.RegularizationTypeId == entity.RegularizationTypeId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            var dbEntity = await _db.RegularizationTypeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.RegularizationTypeId == entity.RegularizationTypeId, ct)
                ?? throw new InvalidOperationException("Record not found.");

            dbEntity.RegularizationTypeName = entity.RegularizationTypeName;
            dbEntity.RegularizationTypeCode = entity.RegularizationTypeCode;
            dbEntity.EditedBy = editedBy;
            dbEntity.EditedAt = DateTime.UtcNow;
            dbEntity.IsActive = entity.IsActive;

            _db.Entry(dbEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync("RegularizationTypeMaster",
                dbEntity.RegularizationTypeId.ToString(),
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
            var e = await _db.RegularizationTypeMasters.FindAsync(new object[] { id }, ct)
                   ?? throw new InvalidOperationException("Record not found.");
            var old = new { e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("RegularizationTypeMaster", e.RegularizationTypeId.ToString(), old, e, reason, editedBy, ct);
            await tx.CommitAsync(ct);
        }

    }
}
