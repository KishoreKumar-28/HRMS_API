using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class RegTypeRepository : IRegTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public RegTypeRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        public async Task<IReadOnlyList<RegularizationTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.RegularizationTypeMasters.AsNoTracking().AsQueryable();

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                qry = qry.Where(x =>
                    EF.Functions.ILike(x.RegularizationTypeCode, $"%{term}%") ||
                    EF.Functions.ILike(x.RegularizationTypeName, $"%{term}%"));
            }

            return await qry.OrderBy(x => x.RegularizationTypeId).ToListAsync(ct);
        }

        public Task<RegularizationTypeMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.RegularizationTypeMasters.AsNoTracking()
                .FirstOrDefaultAsync(x => x.RegularizationTypeId == id, ct);

        public async Task<bool> ExistsByCodeOrNameAsync(string code, string name, int? excludeId = null, CancellationToken ct = default)
        {
            code = code.Trim().ToUpperInvariant();
            name = name.Trim().ToUpperInvariant();

            return await _db.RegularizationTypeMasters
                .AsNoTracking()
                .AnyAsync(x =>
                    x.IsActive &&
                    (x.RegularizationTypeCode.ToUpper() == code || x.RegularizationTypeName.ToUpper() == name) &&
                    (!excludeId.HasValue || x.RegularizationTypeId != excludeId.Value),
                    ct);
        }

        public async Task<RegularizationTypeMaster> CreateAsync(RegularizationTypeMaster entity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.RegularizationTypeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("RegularizationTypeMaster", entity.RegularizationTypeId.ToString(),
                null, entity, $"[CREATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<RegularizationTypeMaster> UpdateAsync(RegularizationTypeMaster oldEntity, RegularizationTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.RegularizationTypeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("RegularizationTypeMaster", newEntity.RegularizationTypeId.ToString(),
                oldEntity, newEntity, $"[UPDATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
            return newEntity;
        }

        public async Task ActivateAsync(RegularizationTypeMaster oldEntity, RegularizationTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.RegularizationTypeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("RegularizationTypeMaster", newEntity.RegularizationTypeId.ToString(),
                oldEntity, new { newEntity.RegularizationTypeId, newEntity.IsActive },
                $"[ACTIVATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(RegularizationTypeMaster oldEntity, RegularizationTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.RegularizationTypeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("RegularizationTypeMaster", newEntity.RegularizationTypeId.ToString(),
                oldEntity, new { newEntity.RegularizationTypeId, newEntity.IsActive },
                $"[DELETE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }
    }
}
