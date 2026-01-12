using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;
using System.Security;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class EmployeeAttendancePolicyRepository : IEmployeeAttendancePolicyRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public EmployeeAttendancePolicyRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        #region LIST

        public async Task<PagedResult<EmployeeAttendancePolicy>> ListAsync(
            int? userId,
            Guid companyId,
            short branchId,
            bool? isActive,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            var query = _db.EmployeeAttendancePolicies
                .Include(x => x.User)
                .Include(x => x.Policy)
                .Where(x => x.User.CompanyId == companyId && x.User.BranchId == branchId);

            if (userId.HasValue && userId > 0)
                query = query.Where(x => x.UserId == userId.Value);

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    (x.User.EmployeeCode != null && EF.Functions.ILike(x.User.EmployeeCode, $"%{search.Trim()}%")) ||
                    (x.User.UserName != null && EF.Functions.ILike(x.User.UserName, $"%{search.Trim()}%")) ||
                    (x.Policy.PolicyName != null && EF.Functions.ILike(x.Policy.PolicyName, $"%{search.Trim()}%")));
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new EmployeeAttendancePolicy
                {
                    MappingId = x.MappingId,
                    UserId = x.UserId,
                    PolicyId = x.PolicyId,
                    EffectiveFrom = x.EffectiveFrom,
                    EffectiveTo = x.EffectiveTo,
                    IsActive = x.IsActive,
                    CreatedBy = x.CreatedBy,
                    EditedBy = x.EditedBy,
                    CreatedAt = x.CreatedAt,
                    EditedAt = x.EditedAt,
                    User = new User
                    {
                        EmployeeCode = x.User.EmployeeCode,
                        UserName = x.User.UserName
                    },
                    Policy = new AttendancePolicy
                    {
                        PolicyName = x.Policy.PolicyName
                    }
                })
                .AsNoTracking()
                .ToListAsync(ct);

            return new PagedResult<EmployeeAttendancePolicy>(
                pageNumber, pageSize, totalCount, items);
        }

        #endregion

        #region CREATE

        public async Task<IReadOnlyList<EmployeeAttendancePolicy>> CreateBulkAsync(
            EmployeeAttendancePolicyCreateDto dto,
            int createdBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default)
        {
            // ─────────────────────────────────────────────────────────────
            // 1. Basic validation
            // ─────────────────────────────────────────────────────────────
            if (dto.EffectiveFrom > dto.EffectiveTo)
                throw new ArgumentException("Effective From date cannot be greater than Effective To date.");

            // ─────────────────────────────────────────────────────────────
            // 2. Validate policy existence and date alignment
            // ─────────────────────────────────────────────────────────────
            var policy = await _db.AttendancePolicies
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.PolicyId == dto.PolicyId &&
                    p.CompanyId == companyId &&
                    p.BranchId == branchId, ct)
                ?? throw new InvalidOperationException("Specified attendance policy does not exist.");

            if (dto.EffectiveFrom < policy.EffectiveFrom ||
                dto.EffectiveTo > policy.EffectiveTo)
            {
                throw new InvalidOperationException(
                    $"Policy effective range ({policy.EffectiveFrom:yyyy-MM-dd} to {policy.EffectiveTo:yyyy-MM-dd}) " +
                    $"does not align with assigned range ({dto.EffectiveFrom:yyyy-MM-dd} to {dto.EffectiveTo:yyyy-MM-dd}).");
            }

            // ─────────────────────────────────────────────────────────────
            // 3. Validate users belong to company & branch
            // ─────────────────────────────────────────────────────────────
            var invalidUsers = await _db.Users
                .AsNoTracking()
                .Where(u =>
                    dto.UserIds.Contains(u.UserId) &&
                    (u.CompanyId != companyId || u.BranchId != branchId))
                .Select(u => u.UserId)
                .ToListAsync(ct);

            if (invalidUsers.Any())
                throw new SecurityException("Employees do not belong to your company or branch.");

            // ─────────────────────────────────────────────────────────────
            // 4. Load all active mappings for given users
            // ─────────────────────────────────────────────────────────────
            var activeMappings = await _db.EmployeeAttendancePolicies
                .Where(e =>
                    dto.UserIds.Contains(e.UserId) &&
                    e.IsActive)
                .ToListAsync(ct);

            var updatedUserIds = new HashSet<int>();

            // ─────────────────────────────────────────────────────────────
            // 5. SAME EffectiveFrom → UPDATE (no INSERT)
            // ─────────────────────────────────────────────────────────────
            var sameStartMappings = activeMappings
                .Where(e => e.EffectiveFrom == dto.EffectiveFrom)
                .ToList();

            foreach (var mapping in sameStartMappings)
            {
                var old = new
                {
                    mapping.PolicyId,
                    mapping.EffectiveTo,
                    mapping.IsActive
                };

                mapping.PolicyId = dto.PolicyId;
                mapping.EffectiveTo = dto.EffectiveTo;
                mapping.EditedBy = createdBy;
                mapping.EditedAt = DateTime.UtcNow;

                updatedUserIds.Add(mapping.UserId);

                await _audit.AddAsync(
                    "EmployeeAttendancePolicies",
                    mapping.MappingId.ToString(),
                    old,
                    new
                    {
                        mapping.PolicyId,
                        mapping.EffectiveTo
                    },
                    "[AUTO-UPDATE] Employee attendance policy",
                    createdBy,
                    ct);
            }

            // ─────────────────────────────────────────────────────────────
            // 6. OVERLAP → AUTO-EXPIRE
            // ─────────────────────────────────────────────────────────────
            var overlappingMappings = activeMappings
                .Where(e =>
                    e.EffectiveFrom < dto.EffectiveFrom &&
                    (e.EffectiveTo == null || e.EffectiveTo >= dto.EffectiveFrom))
                .ToList();

            foreach (var mapping in overlappingMappings)
            {
                var old = new
                {
                    mapping.EffectiveTo,
                    mapping.IsActive
                };

                mapping.EffectiveTo = dto.EffectiveFrom.AddDays(-1);
                mapping.IsActive = false;
                mapping.EditedBy = createdBy;
                mapping.EditedAt = DateTime.UtcNow;

                await _audit.AddAsync(
                    "EmployeeAttendancePolicies",
                    mapping.MappingId.ToString(),
                    old,
                    new
                    {
                        mapping.EffectiveTo,
                        mapping.IsActive
                    },
                    "[AUTO-EXPIRE] Employee attendance policy",
                    createdBy,
                    ct);
            }

            // ─────────────────────────────────────────────────────────────
            // 7. INSERT only remaining users
            // ─────────────────────────────────────────────────────────────
            var entities = dto.UserIds
                .Where(uid => !updatedUserIds.Contains(uid))
                .Select(uid => new EmployeeAttendancePolicy
                {
                    UserId = uid,
                    PolicyId = dto.PolicyId,
                    EffectiveFrom = dto.EffectiveFrom,
                    EffectiveTo = dto.EffectiveTo,
                    IsActive = true,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                })
                .ToList();

            // ─────────────────────────────────────────────────────────────
            // 8. Transaction (expiry + update + insert)
            // ─────────────────────────────────────────────────────────────
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.EmployeeAttendancePolicies.UpdateRange(activeMappings);

            if (entities.Any())
                await _db.EmployeeAttendancePolicies.AddRangeAsync(entities, ct);

            await _db.SaveChangesAsync(ct);

            foreach (var e in entities)
            {
                await _audit.AddAsync(
                    "EmployeeAttendancePolicies",
                    e.MappingId.ToString(),
                    null,
                    e,
                    "[CREATE] Assign Employee attendance policy",
                    createdBy,
                    ct);
            }

            await tx.CommitAsync(ct);

            return entities;
        }

        #endregion

        #region UPDATE

        public async Task<EmployeeAttendancePolicy> UpdateAsync(
            int id,
            EmployeeAttendancePolicyUpdateDto dto,
            int editedBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default)
        {
            var entity = await _db.EmployeeAttendancePolicies
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.MappingId == id, ct)
                ?? throw new InvalidOperationException("Employee policy mapping not found.");

            if (entity.User == null ||
                entity.User.CompanyId != companyId ||
                entity.User.BranchId != branchId)
            {
                throw new SecurityException("You cannot update a policy of another company or branch.");
            }

            var old = new { entity.PolicyId, entity.EffectiveFrom, entity.EffectiveTo, entity.IsActive };

            entity.PolicyId = dto.PolicyId;
            entity.EffectiveFrom = dto.EffectiveFrom;
            entity.EffectiveTo = dto.EffectiveTo;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.EmployeeAttendancePolicies.Update(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("EmployeeAttendancePolicies", entity.MappingId.ToString(),
                old, entity, "[UPDATE] Employee attendance policy", editedBy, ct);

            await tx.CommitAsync(ct);
            return entity;
        }

        #endregion

        #region DELETE

        public async Task DeleteAsync(
            int id,
            int editedBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default)
        {
            var entity = await _db.EmployeeAttendancePolicies
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.MappingId == id, ct)
                ?? throw new InvalidOperationException("EmployeePolicy not found.");

            if (entity.User.CompanyId != companyId || entity.User.BranchId != branchId)
                throw new SecurityException("You cannot delete a policy from another company or branch.");

            if (!entity.IsActive) return;

            var old = new { entity.MappingId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.EmployeeAttendancePolicies.Update(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("EmployeeAttendancePolicies", entity.MappingId.ToString(),
                old, new { entity.MappingId, entity.IsActive },
                "[DELETE] Employee attendance policy", editedBy, ct);

            await tx.CommitAsync(ct);
        }

        #endregion

        #region ACTIVATE

        public async Task ActivateAsync(
            int id,
            bool active,
            int editedBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default)
        {
            var entity = await _db.EmployeeAttendancePolicies
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.MappingId == id, ct)
                ?? throw new InvalidOperationException("EmployeePolicy not found.");

            if (entity.User.CompanyId != companyId || entity.User.BranchId != branchId)
                throw new SecurityException("You cannot activate/deactivate policies from another company or branch.");

            var old = new { entity.MappingId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.EmployeeAttendancePolicies.Update(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("EmployeeAttendancePolicies", entity.MappingId.ToString(),
                old, new { entity.MappingId, entity.IsActive },
                "[ACTIVATE] Employee attendance policy", editedBy, ct);

            await tx.CommitAsync(ct);
        }

        #endregion
    }
}
