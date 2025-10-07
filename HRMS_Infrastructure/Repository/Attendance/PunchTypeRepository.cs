using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class PunchTypeRepository : IPunchTypeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public PunchTypeRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        public async Task<IReadOnlyList<PunchTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var query = _db.PunchTypeMasters.AsNoTracking().AsQueryable();

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(x =>
                    EF.Functions.ILike(x.PunchTypeCode, $"%{term}%") ||
                    EF.Functions.ILike(x.PunchTypeName, $"%{term}%"));
            }

            return await query.OrderBy(x => x.PunchTypeId).ToListAsync(ct);
        }

        public Task<PunchTypeMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.PunchTypeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.PunchTypeId == id, ct);

        public async Task<bool> ExistsByCodeOrNameAsync(string code, string name, int? excludeId = null, CancellationToken ct = default)
        {
            code = code.Trim().ToUpperInvariant();
            name = name.Trim().ToUpperInvariant();

            return await _db.PunchTypeMasters
                .AsNoTracking()
                .AnyAsync(x =>
                    x.IsActive &&
                    (x.PunchTypeCode.ToUpper() == code || x.PunchTypeName.ToUpper() == name) &&
                    (!excludeId.HasValue || x.PunchTypeId != excludeId.Value),
                    ct);
        }

        public async Task<PunchTypeMaster> CreateAsync(PunchTypeMaster entity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.PunchTypeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("PunchTypeMaster", entity.PunchTypeId.ToString(), null, entity, $"[CREATE] {reason.Trim()}", userId, ct);
            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<PunchTypeMaster> UpdateAsync(PunchTypeMaster oldEntity, PunchTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.PunchTypeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("PunchTypeMaster", newEntity.PunchTypeId.ToString(), oldEntity, newEntity, $"[UPDATE] {reason.Trim()}", userId, ct);
            await tx.CommitAsync(ct);
            return newEntity;
        }

        public async Task ActivateAsync(PunchTypeMaster oldEntity, PunchTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.PunchTypeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("PunchTypeMaster", newEntity.PunchTypeId.ToString(), oldEntity,
                new { newEntity.PunchTypeId, newEntity.IsActive }, $"[ACTIVATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(PunchTypeMaster oldEntity, PunchTypeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.PunchTypeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("PunchTypeMaster", newEntity.PunchTypeId.ToString(), oldEntity,
                new { newEntity.PunchTypeId, newEntity.IsActive }, $"[DELETE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }
    }
}
