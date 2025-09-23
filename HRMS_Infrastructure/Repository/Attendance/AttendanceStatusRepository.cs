using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceStatusRepository : IAttendanceStatusRepository
    {
        private readonly HRMSDbContext _db;
        public AttendanceStatusRepository(HRMSDbContext db) => _db = db;

        public async Task<IReadOnlyList<AttendanceStatusMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.AttendanceStatusMasters.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                qry = qry.Where(x => x.StatusCode.Contains(q) || x.StatusName.Contains(q));

            return await qry.OrderBy(x => x.StatusName).ToListAsync(ct);
        }

        public Task<AttendanceStatusMaster?> GetAsync(int id, CancellationToken ct = default)
        {
            return _db.AttendanceStatusMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.StatusId == id, ct);
        }

        public async Task<AttendanceStatusMaster> CreateAsync(AttendanceStatusMaster entity, CancellationToken ct = default)
        {
            _db.AttendanceStatusMasters.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<AttendanceStatusMaster> UpdateAsync(AttendanceStatusMaster entity, CancellationToken ct = default)
        {
            _db.AttendanceStatusMasters.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task DeleteAsync(AttendanceStatusMaster entity, CancellationToken ct = default)
        {
            _db.AttendanceStatusMasters.Update(entity);
            await _db.SaveChangesAsync(ct);
        }
    }
}
