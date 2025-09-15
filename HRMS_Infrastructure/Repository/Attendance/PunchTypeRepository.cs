using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class PunchTypeRepository : IPunchTypeRepository
    {
        private readonly HRMSDbContext _db;
        public PunchTypeRepository(HRMSDbContext db) => _db = db;

        public async Task<IReadOnlyList<PunchTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.PunchTypeMasters.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                qry = qry.Where(x => x.PunchTypeCode.Contains(q) || x.PunchTypeName.Contains(q));

            return await qry.OrderBy(x => x.PunchTypeId).ToListAsync(ct);
        }

        public async Task<PunchTypeMaster?> GetAsync(int id, CancellationToken ct = default)
        {
            return await _db.PunchTypeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PunchTypeId == id, ct);
        }

        public async Task<PunchTypeMaster> CreateAsync(PunchTypeMaster entity, CancellationToken ct = default)
        {
            _db.PunchTypeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<PunchTypeMaster> UpdateAsync(PunchTypeMaster entity, CancellationToken ct = default)
        {
            _db.PunchTypeMasters.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task DeleteAsync(PunchTypeMaster entity, CancellationToken ct = default)
        {
            _db.PunchTypeMasters.Update(entity);
            await _db.SaveChangesAsync(ct);
        }
    }
}
