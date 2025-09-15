using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceDeviceRepository : IAttendanceDeviceRepository
    {
        private readonly HRMSDbContext _db;
        public AttendanceDeviceRepository(HRMSDbContext db) => _db = db;

        public async Task<IReadOnlyList<AttendanceDevice>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.AttendanceDevices.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                qry = qry.Where(x => x.DeviceName.Contains(q));

            return await qry.OrderBy(x => x.DeviceId).ToListAsync(ct);
        }

        public async Task<AttendanceDevice?> GetAsync(int id, CancellationToken ct = default)
        {
            return await _db.AttendanceDevices
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DeviceId == id, ct);
        }

        public async Task<AttendanceDevice> CreateAsync(AttendanceDevice entity, CancellationToken ct = default)
        {
            _db.AttendanceDevices.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<AttendanceDevice> UpdateAsync(AttendanceDevice entity, CancellationToken ct = default)
        {
            _db.AttendanceDevices.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task DeleteAsync(AttendanceDevice entity, CancellationToken ct = default)
        {
            _db.AttendanceDevices.Update(entity); // mark inactive at service level
            await _db.SaveChangesAsync(ct);
        }
    }
}
