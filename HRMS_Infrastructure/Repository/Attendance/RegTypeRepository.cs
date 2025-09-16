using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class RegTypeRepository : IRegTypeRepository
    {
        private readonly HRMSDbContext _db;
        public RegTypeRepository(HRMSDbContext db) => _db = db;

        public async Task<IReadOnlyList<RegularizationTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.RegularizationTypeMasters.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                qry = qry.Where(x => x.RegularizationTypeCode.Contains(q) || x.RegularizationTypeName.Contains(q));

            return await qry.OrderBy(x => x.RegularizationTypeId).ToListAsync(ct);
        }

        public Task<RegularizationTypeMaster?> GetAsync(int id, CancellationToken ct = default)
        {
            return _db.RegularizationTypeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.RegularizationTypeId == id, ct);
        }

        public async Task<RegularizationTypeMaster> CreateAsync(RegularizationTypeMaster entity, CancellationToken ct = default)
        {
            _db.RegularizationTypeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<RegularizationTypeMaster> UpdateAsync(RegularizationTypeMaster entity, CancellationToken ct = default)
        {
            _db.RegularizationTypeMasters.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task DeleteAsync(RegularizationTypeMaster entity, CancellationToken ct = default)
        {
            _db.RegularizationTypeMasters.Update(entity);
            await _db.SaveChangesAsync(ct);
        }
    }
}
