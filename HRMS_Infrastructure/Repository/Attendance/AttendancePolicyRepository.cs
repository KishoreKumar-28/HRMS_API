using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendancePolicyRepository : IAttendancePolicyRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public AttendancePolicyRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        public async Task<PagedResult<AttendancePolicy>> ListPagedAsync(
            Guid companyId, short branchId, bool? isActive, string? q,
            int page, int pageSize, CancellationToken ct = default)
        {
            var query = _db.AttendancePolicies
                .Where(x => x.CompanyId == companyId && x.BranchId == branchId);

            // --- Automatically deactivate expired policies ---
            var expiredPolicies = await query
                    .Where(x => x.IsActive && x.EffectiveTo.HasValue && x.EffectiveTo.Value < DateOnly.FromDateTime(DateTime.UtcNow))
                    .OrderByDescending(x => x.CreatedAt)
                    .ToListAsync(ct);

            if (expiredPolicies.Any())
            {
                foreach (var p in expiredPolicies)
                {
                    AppLogger.Info($"[AUTO-DEACTIVATE] AttendancePolicy ID={p.PolicyId} expired on {p.EffectiveTo:yyyy-MM-dd}. Marking inactive.");

                    p.IsActive = false;
                    p.EditedAt = DateTime.UtcNow;

                    _db.Entry(p).State = EntityState.Modified;
                }

                await _db.SaveChangesAsync(ct);
            }

            if (isActive is not null)
                query = query.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(x => EF.Functions.ILike(x.PolicyName, $"%{term}%"));
            }

            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);

            return new PagedResult<AttendancePolicy>(page, pageSize, totalCount, items);
        }
        public async Task<AttendancePolicy?> GetAsync(int id, CancellationToken ct = default)
        {
            var entity = await _db.AttendancePolicies.FirstOrDefaultAsync(x => x.PolicyId == id, ct);

            if (entity is null)
                return null;

            if (entity.IsActive && entity.EffectiveTo.HasValue && entity.EffectiveTo.Value < DateOnly.FromDateTime(DateTime.UtcNow))
            {
                entity.IsActive = false;
                _db.AttendancePolicies.Update(entity);
                await _db.SaveChangesAsync(ct);
                AppLogger.Info($"[AUTO-DEACTIVATE] AttendancePolicy ID={entity.PolicyId} expired on {entity.EffectiveTo:yyyy-MM-dd}. Marking inactive.");
            }

            return entity;
        }

        public async Task<bool> ExistsByNameAsync(Guid companyId, short branchId, string name, int? excludeId = null, CancellationToken ct = default)
        {
            name = name.Trim().ToUpperInvariant();

            return await _db.AttendancePolicies
                .AsNoTracking()
                .AnyAsync(x =>
                    x.IsActive &&
                    x.CompanyId == companyId &&
                    x.BranchId == branchId &&
                    x.PolicyName.ToUpper() == name &&
                    (!excludeId.HasValue || x.PolicyId != excludeId.Value),
                    ct);
        }

        public async Task<AttendancePolicy> CreateAsync(AttendancePolicy entity, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendancePolicies.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendancePolicies", entity.PolicyId.ToString(),
                null, entity, "[CREATE] Attendance policy", userId, ct);

            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<AttendancePolicy> UpdateAsync(
            AttendancePolicy oldEntity,
            AttendancePolicy newEntity,
            int userId,
            CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var tracked = _db.ChangeTracker.Entries<AttendancePolicy>()
                .FirstOrDefault(e => e.Entity.PolicyId == newEntity.PolicyId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            _db.Entry(newEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendancePolicies", newEntity.PolicyId.ToString(),
                oldEntity, newEntity, "[UPDATE] Attendance policy", userId, ct);

            await tx.CommitAsync(ct);
            return newEntity;
        }

        public async Task ActivateAsync(
            AttendancePolicy oldEntity,
            AttendancePolicy newEntity,
            int userId,
            CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var tracked = _db.ChangeTracker.Entries<AttendancePolicy>()
                .FirstOrDefault(e => e.Entity.PolicyId == newEntity.PolicyId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            _db.Entry(newEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendancePolicies", newEntity.PolicyId.ToString(),
                oldEntity, new { newEntity.PolicyId, newEntity.IsActive },
                "[ACTIVATE] Attendance policy", userId, ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(
            AttendancePolicy oldEntity,
            AttendancePolicy newEntity,
            int userId,
            CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var tracked = _db.ChangeTracker.Entries<AttendancePolicy>()
                .FirstOrDefault(e => e.Entity.PolicyId == newEntity.PolicyId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            _db.Entry(newEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendancePolicies", newEntity.PolicyId.ToString(),
                oldEntity, new { newEntity.PolicyId, newEntity.IsActive },
                "[DELETE] Attendance policy", userId, ct);

            await tx.CommitAsync(ct);
        }
    }
}
