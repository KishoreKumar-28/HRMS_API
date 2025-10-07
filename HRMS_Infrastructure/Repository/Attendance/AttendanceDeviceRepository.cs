using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceDeviceRepository : IAttendanceDeviceRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public AttendanceDeviceRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        public async Task<IReadOnlyList<AttendanceDevice>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.AttendanceDevices.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                qry = qry.Where(x => EF.Functions.ILike(x.DeviceName, $"%{term}%"));
            }

            return await qry.OrderBy(x => x.DeviceId).ToListAsync(ct);
        }

        public Task<AttendanceDevice?> GetAsync(int id, CancellationToken ct = default)
            => _db.AttendanceDevices.AsNoTracking().FirstOrDefaultAsync(x => x.DeviceId == id, ct);

        public async Task<bool> ExistsByNameAsync(string deviceName, int? excludeId = null, CancellationToken ct = default)
        {
            deviceName = deviceName.Trim().ToUpperInvariant();

            return await _db.AttendanceDevices
                .AsNoTracking()
                .AnyAsync(x =>
                    x.IsActive &&
                    x.DeviceName.ToUpper() == deviceName &&
                    (!excludeId.HasValue || x.DeviceId != excludeId.Value),
                    ct);
        }

        public async Task<AttendanceDevice> CreateAsync(AttendanceDevice entity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendanceDevices.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendanceDevice", entity.DeviceId.ToString(), null, entity,
                $"[CREATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<AttendanceDevice> UpdateAsync(AttendanceDevice oldEntity, AttendanceDevice newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendanceDevices.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendanceDevice", newEntity.DeviceId.ToString(),
                oldEntity, newEntity, $"[UPDATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
            return newEntity;
        }

        public async Task ActivateAsync(AttendanceDevice oldEntity, AttendanceDevice newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendanceDevices.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendanceDevice", newEntity.DeviceId.ToString(),
                oldEntity, new { newEntity.DeviceId, newEntity.IsActive },
                $"[ACTIVATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(AttendanceDevice oldEntity, AttendanceDevice newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendanceDevices.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendanceDevice", newEntity.DeviceId.ToString(),
                oldEntity, new { newEntity.DeviceId, newEntity.IsActive },
                $"[DELETE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }
    }
}
