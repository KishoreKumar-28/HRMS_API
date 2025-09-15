using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class DeviceTypeRepository : IDeviceTypeRepository
    {
        private readonly HRMSDbContext _db;
        public DeviceTypeRepository(HRMSDbContext db) => _db = db;

        public async Task<IReadOnlyList<DeviceTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.DeviceTypeMasters.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                qry = qry.Where(x => x.DeviceTypeCode.Contains(q) || x.DeviceTypeName.Contains(q));

            return await qry.OrderBy(x => x.DeviceTypeId).ToListAsync(ct);
        }

        public async Task<DeviceTypeMaster?> GetAsync(int id, CancellationToken ct = default)
        {
            return await _db.DeviceTypeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DeviceTypeId == id, ct);
        }

        public async Task<DeviceTypeMaster> CreateAsync(DeviceTypeMaster entity, CancellationToken ct = default)
        {
            _db.DeviceTypeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<DeviceTypeMaster> UpdateAsync(DeviceTypeMaster entity, CancellationToken ct = default)
        {
            _db.DeviceTypeMasters.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task DeleteAsync(DeviceTypeMaster entity, CancellationToken ct = default)
        {
            _db.DeviceTypeMasters.Update(entity);
            await _db.SaveChangesAsync(ct);
        }
    }
}
