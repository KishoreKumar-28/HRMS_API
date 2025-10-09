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

        public async Task<IReadOnlyList<AttendanceDevice>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var query = _db.AttendanceDevices.Include(x => x.DeviceType).AsNoTracking();
            if (isActive is not null) query = query.Where(x => x.IsActive == isActive);
            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => EF.Functions.ILike(x.DeviceName, $"%{q.Trim()}%"));
            return await query.OrderBy(x => x.DeviceName).ToListAsync(ct);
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
            try
            {
                _db.AttendanceDevices.Add(entity);
                await _db.SaveChangesAsync(ct);
                await _auditRepo.AddAsync("AttendanceDevice", entity.DeviceId.ToString(), null, entity, reason, createdBy, ct);
                await tx.CommitAsync(ct);
                return entity;
            }
            catch { await tx.RollbackAsync(ct); throw; }
        }

        public async Task<AttendanceDevice> UpdateAsync(AttendanceDevice entity, object oldSnapshot, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                _db.AttendanceDevices.Update(entity);
                await _db.SaveChangesAsync(ct);
                await _auditRepo.AddAsync("AttendanceDevice", entity.DeviceId.ToString(), oldSnapshot, entity, reason, editedBy, ct);
                await tx.CommitAsync(ct);
                return entity;
            }
            catch { await tx.RollbackAsync(ct); throw; }
        }

        public async Task ActivateAsync(int id, bool active, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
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
            catch { await tx.RollbackAsync(ct); throw; }
        }

        public async Task DeleteAsync(int id, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                var e = await _db.AttendanceDevices.FindAsync(new object[] { id }, ct)
                    ?? throw new InvalidOperationException("Record not found.");
                var old = new { e.DeviceName, e.DeviceTypeId, e.IsActive };
                _db.AttendanceDevices.Remove(e);
                await _db.SaveChangesAsync(ct);
                await _auditRepo.AddAsync("AttendanceDevice", id.ToString(), old, null, reason, editedBy, ct);
                await tx.CommitAsync(ct);
            }
            catch { await tx.RollbackAsync(ct); throw; }
        }
    }
}
