using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class DeviceTypeRepository : IDeviceTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _auditRepo;

        public DeviceTypeRepository(HRMSDbContext db, IAuditRepository auditRepo)
        {
            _db = db;
            _auditRepo = auditRepo;
        }

        public async Task<(IReadOnlyList<DeviceTypeMaster> Items, int TotalCount)> ListAsync(
            bool? isActive, string? q, int page, int pageSize, CancellationToken ct = default)
        {
            if (page <= 0) throw new ArgumentOutOfRangeException(nameof(page));
            if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));

            var query = _db.DeviceTypeMasters.AsNoTracking();

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => EF.Functions.ILike(x.DeviceTypeName, $"%{q.Trim()}%"));

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.DeviceTypeName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public Task<DeviceTypeMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.DeviceTypeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.DeviceTypeId == id, ct);

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default)
        {
            var upper = name.Trim().ToUpperInvariant();
            return await _db.DeviceTypeMasters.AsNoTracking()
                .AnyAsync(x => x.DeviceTypeName.ToUpper() == upper &&
                               (!excludeId.HasValue || x.DeviceTypeId != excludeId), ct);
        }

        public async Task<DeviceTypeMaster> CreateAsync(DeviceTypeMaster entity, string reason, int createdBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.DeviceTypeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("DeviceTypeMaster", entity.DeviceTypeId.ToString(), null, entity, reason, createdBy, ct);
            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<DeviceTypeMaster> UpdateAsync(
            DeviceTypeMaster entity,
            object oldSnapshot,
            string reason,
            int editedBy,
            CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var tracked = _db.ChangeTracker.Entries<DeviceTypeMaster>()
                    .FirstOrDefault(e => e.Entity.DeviceTypeId == entity.DeviceTypeId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            var dbEntity = await _db.DeviceTypeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DeviceTypeId == entity.DeviceTypeId, ct)
                ?? throw new InvalidOperationException("Record not found.");

            dbEntity.DeviceTypeName = entity.DeviceTypeName;
            dbEntity.DeviceTypeCode = entity.DeviceTypeCode;
            dbEntity.EditedBy = editedBy;
            dbEntity.EditedAt = DateTime.UtcNow;
            dbEntity.IsActive = entity.IsActive;

            _db.Entry(dbEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync("DeviceTypeMaster", dbEntity.DeviceTypeId.ToString(), oldSnapshot, dbEntity, reason, editedBy, ct);
            await tx.CommitAsync(ct);
            return dbEntity;
        }

        public async Task ActivateAsync(int id, bool active, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var e = await _db.DeviceTypeMasters.FindAsync(new object[] { id }, ct)
                   ?? throw new InvalidOperationException("Record not found.");
            var old = new { e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("DeviceTypeMaster", e.DeviceTypeId.ToString(), old, e, reason, editedBy, ct);
            await tx.CommitAsync(ct);
        }
        public async Task<bool> ExistsAsync(short id, CancellationToken ct = default)
        {
            return await _db.DeviceTypeMasters.AsNoTracking().AnyAsync(x => x.DeviceTypeId == id && x.IsActive, ct);
        }
    }
}
