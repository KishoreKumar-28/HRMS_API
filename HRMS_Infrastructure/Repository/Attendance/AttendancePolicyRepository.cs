using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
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

        public async Task<IReadOnlyList<AttendancePolicy>> ListAsync(Guid companyId, short branchId, bool? isActive, string? q, CancellationToken ct = default)
        {
            var qry = _db.AttendancePolicies.AsNoTracking()
                        .Where(x => x.CompanyId == companyId && x.BranchId == branchId);

            if (isActive is not null)
                qry = qry.Where(x => x.IsActive == isActive);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                qry = qry.Where(x => EF.Functions.ILike(x.PolicyName, $"%{term}%"));
            }

            return await qry.OrderBy(x => x.PolicyName).ToListAsync(ct);
        }

        public Task<AttendancePolicy?> GetAsync(int id, CancellationToken ct = default)
            => _db.AttendancePolicies.AsNoTracking().FirstOrDefaultAsync(x => x.PolicyId == id, ct);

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

        public async Task<AttendancePolicy> CreateAsync(AttendancePolicy entity, string reason, int userId, CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.AttendancePolicies.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendancePolicies", entity.PolicyId.ToString(),
                null, entity, $"[CREATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<AttendancePolicy> UpdateAsync(
            AttendancePolicy oldEntity,
            AttendancePolicy newEntity,
            string reason,
            int userId,
            CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            // ✅ Detach any existing tracked entity with the same key
            var tracked = _db.ChangeTracker.Entries<AttendancePolicy>()
                .FirstOrDefault(e => e.Entity.PolicyId == newEntity.PolicyId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            _db.Entry(newEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendancePolicies", newEntity.PolicyId.ToString(),
                oldEntity, newEntity, $"[UPDATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
            return newEntity;
        }

        public async Task ActivateAsync(
            AttendancePolicy oldEntity,
            AttendancePolicy newEntity,
            string reason,
            int userId,
            CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            // ✅ Detach any existing tracked entity
            var tracked = _db.ChangeTracker.Entries<AttendancePolicy>()
                .FirstOrDefault(e => e.Entity.PolicyId == newEntity.PolicyId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            _db.Entry(newEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendancePolicies", newEntity.PolicyId.ToString(),
                oldEntity, new { newEntity.PolicyId, newEntity.IsActive },
                $"[ACTIVATE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(
            AttendancePolicy oldEntity,
            AttendancePolicy newEntity,
            string reason,
            int userId,
            CancellationToken ct = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            // ✅ Detach tracked copy before update
            var tracked = _db.ChangeTracker.Entries<AttendancePolicy>()
                .FirstOrDefault(e => e.Entity.PolicyId == newEntity.PolicyId);
            if (tracked != null)
                tracked.State = EntityState.Detached;

            _db.Entry(newEntity).State = EntityState.Modified;
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("AttendancePolicies", newEntity.PolicyId.ToString(),
                oldEntity, new { newEntity.PolicyId, newEntity.IsActive },
                $"[DELETE] {reason.Trim()}", userId, ct);

            await tx.CommitAsync(ct);
        }
    }
}
