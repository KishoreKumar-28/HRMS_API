using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceDeviceRepository : IAttendanceDeviceRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _auditRepo;

        public AttendanceDeviceRepository(HRMSDbContext db, IAuditRepository auditRepo)
        {
            _db = db;
            _auditRepo = auditRepo;
        }

        public async Task<(IReadOnlyList<AttendanceDevice> Items, int TotalCount)> ListAsync(
            bool? isActive, string? q, int page, int pageSize, CancellationToken ct = default)
        {
            if (page <= 0) throw new ArgumentOutOfRangeException(nameof(page));
            if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));

            var query = _db.AttendanceDevices.Include(x => x.DeviceType).AsNoTracking();

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => EF.Functions.ILike(x.DeviceName, $"%{q.Trim()}%"));

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(x => x.DeviceName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public Task<AttendanceDevice?> GetAsync(int id, CancellationToken ct = default)
            => _db.AttendanceDevices.Include(x => x.DeviceType)
                .AsNoTracking().FirstOrDefaultAsync(x => x.DeviceId == id, ct);

        public async Task<bool> ExistsByNameAsync(string name, int deviceTypeId, int? excludeId = null, CancellationToken ct = default)
        {
            var upper = name.Trim().ToUpperInvariant();
            return await _db.AttendanceDevices.AsNoTracking()
                .AnyAsync(x => x.IsActive && x.DeviceName.ToUpper() == upper &&
                               x.DeviceTypeId == deviceTypeId &&
                               (!excludeId.HasValue || x.DeviceId != excludeId), ct);
        }

        public async Task<AttendanceDevice> CreateAsync(AttendanceDevice entity, string reason, int createdBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.AttendanceDevices.Add(entity);
            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("AttendanceDevice", entity.DeviceId.ToString(), null, entity, reason, createdBy, ct);
            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<AttendanceDevice> UpdateAsync(
            AttendanceDevice entity,
            object oldSnapshot,
            string reason,
            int editedBy,
            CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var tracked = _db.ChangeTracker.Entries<AttendanceDevice>()
                     .FirstOrDefault(e => e.Entity.DeviceId == entity.DeviceId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            var dbEntity = await _db.AttendanceDevices
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DeviceId == entity.DeviceId, ct)
                ?? throw new InvalidOperationException("Record not found.");

            dbEntity.DeviceName = entity.DeviceName;
            dbEntity.DeviceTypeId = entity.DeviceTypeId;
            dbEntity.EditedBy = entity.EditedBy;
            dbEntity.EditedAt = DateTime.UtcNow;

            _db.Entry(dbEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync("AttendanceDevice", dbEntity.DeviceId.ToString(), oldSnapshot, dbEntity, reason, editedBy, ct);
            await tx.CommitAsync(ct);
            return dbEntity;
        }

        public async Task ActivateAsync(int id, bool active, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var e = await _db.AttendanceDevices.FindAsync(new object[] { id }, ct)
                    ?? throw new InvalidOperationException("Record not found.");
            var old = new { e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            await _auditRepo.AddAsync("AttendanceDevice", e.DeviceId.ToString(), old, e, reason, editedBy, ct);
            await tx.CommitAsync(ct);
        }

    }
}
