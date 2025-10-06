using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class PunchModeRepository : IPunchModeRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public PunchModeRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        public async Task<IReadOnlyList<PunchModeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            var query = _db.PunchModeMasters.AsNoTracking().AsQueryable();

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(x =>
                    EF.Functions.ILike(x.PunchModeCode, $"%{term}%") ||
                    EF.Functions.ILike(x.PunchModeName, $"%{term}%"));
            }

            return await query.OrderBy(x => x.PunchModeId).ToListAsync(ct);
        }

        public Task<PunchModeMaster?> GetAsync(int id, CancellationToken ct = default)
            => _db.PunchModeMasters.AsNoTracking().FirstOrDefaultAsync(x => x.PunchModeId == id, ct);

        public async Task<bool> ExistsByCodeOrNameAsync(string code, string name, int? excludeId = null, CancellationToken ct = default)
        {
            code = code.Trim().ToUpperInvariant();
            name = name.Trim().ToUpperInvariant();

            return await _db.PunchModeMasters
                .AsNoTracking()
                .AnyAsync(x =>
                    x.IsActive &&
                    (x.PunchModeCode.ToUpper() == code || x.PunchModeName.ToUpper() == name) &&
                    (!excludeId.HasValue || x.PunchModeId != excludeId.Value),
                    ct);
        }

        public async Task<PunchModeMaster> CreateAsync(PunchModeMaster entity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.PunchModeMasters.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("PunchModeMaster", entity.PunchModeId.ToString(), null, entity, $"[CREATE] {reason.Trim()}", userId, ct);
            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<PunchModeMaster> UpdateAsync(PunchModeMaster oldEntity, PunchModeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.PunchModeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("PunchModeMaster", newEntity.PunchModeId.ToString(), oldEntity, newEntity, $"[UPDATE] {reason.Trim()}", userId, ct);
            await tx.CommitAsync(ct);
            return newEntity;
        }

        public async Task ActivateAsync(PunchModeMaster oldEntity, PunchModeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.PunchModeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("PunchModeMaster", newEntity.PunchModeId.ToString(), oldEntity,
                new { newEntity.PunchModeId, newEntity.IsActive }, $"[ACTIVATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(PunchModeMaster oldEntity, PunchModeMaster newEntity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.PunchModeMasters.Update(newEntity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("PunchModeMaster", newEntity.PunchModeId.ToString(), oldEntity,
                new { newEntity.PunchModeId, newEntity.IsActive }, $"[DELETE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }
    }
}
