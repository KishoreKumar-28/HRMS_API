using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceLocationRepository : IAttendanceLocationRepository
    {
        private readonly HRMSDbContext _db;
        public AttendanceLocationRepository(HRMSDbContext db) => _db = db;

        public async Task<IReadOnlyList<AttendanceLocation>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.AttendanceLocations.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                qry = qry.Where(x => x.LocationName.Contains(q));

            return await qry.OrderBy(x => x.LocationName).ToListAsync(ct);
        }

        public async Task<AttendanceLocation?> GetAsync(int id, CancellationToken ct = default)
        {
            return await _db.AttendanceLocations
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.LocationId == id, ct);
        }

        public async Task<AttendanceLocation> CreateAsync(AttendanceLocation entity, CancellationToken ct = default)
        {
            _db.AttendanceLocations.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<AttendanceLocation> UpdateAsync(AttendanceLocation entity, CancellationToken ct = default)
        {
            _db.AttendanceLocations.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task DeleteAsync(AttendanceLocation entity, CancellationToken ct = default)
        {
            _db.AttendanceLocations.Update(entity); // mark inactive at service level
            await _db.SaveChangesAsync(ct);
        }
    }
}
