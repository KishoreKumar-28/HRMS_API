using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class PunchModeRepository : IPunchModeRepository
    {
        private readonly HRMSDbContext _db;
        public PunchModeRepository(HRMSDbContext db) => _db = db;

        public async Task<IReadOnlyList<PunchModeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.PunchModeMasters.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
                qry = qry.Where(x => x.PunchModeCode.Contains(q) || x.PunchModeName.Contains(q));

            return await qry.OrderBy(x => x.PunchModeId).ToListAsync(ct);
        }

        public async Task<PunchModeMaster?> GetAsync(int id, CancellationToken ct = default)
        {
            return await _db.PunchModeMasters
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.PunchModeId == id, ct);
        }

        public async Task<PunchModeMaster> CreateAsync(PunchModeMaster entity, CancellationToken ct = default)
        {
            _db.PunchModeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<PunchModeMaster> UpdateAsync(PunchModeMaster entity, CancellationToken ct = default)
        {
            _db.PunchModeMasters.Update(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task DeleteAsync(PunchModeMaster entity, CancellationToken ct = default)
        {
            _db.PunchModeMasters.Update(entity);
            await _db.SaveChangesAsync(ct);
        }
    }
}
