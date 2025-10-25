using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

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
            // Base query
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
                var term = search.Trim().ToLower();
                query = query.Where(x =>
                    (x.User.EmployeeCode != null && x.User.EmployeeCode.ToLower().Contains(term)) ||
                    (x.User.UserName != null && x.User.UserName.ToLower().Contains(term)));
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(x => x.EffectiveFrom)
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
                Page: pageNumber,
                PageSize: pageSize,
                TotalCount: totalCount,
                Items: items);
        }


        public async Task<EmployeeAttendancePolicy?> GetAsync(int id, CancellationToken ct = default)
        {
            return await _db.EmployeeAttendancePolicies
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.MappingId == id, ct);
        }
        public async Task<IReadOnlyList<EmployeeAttendancePolicy>> CreateBulkAsync(
            EmployeeAttendancePolicyCreateDto dto,
            int createdBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default)
        {
            if (dto.EffectiveFrom > dto.EffectiveTo)
                throw new ArgumentException("Effective From date cannot be greater than Effective To date.");

            // Validate employees
            var invalidUsers = await _db.Users
                .AsNoTracking()
                .Where(u => dto.UserIds.Contains(u.UserId) &&
                            (u.CompanyId != companyId || u.BranchId != branchId))
                .Select(u => u.UserId)
                .ToListAsync(ct);

            if (invalidUsers.Any())
            {
                var ids = string.Join(", ", invalidUsers);
                throw new SecurityException($"Employees {ids} do not belong to your company/branch.");
            }

            var entities = dto.UserIds.Select(uid => new EmployeeAttendancePolicy
            {
                UserId = uid,
                PolicyId = dto.PolicyId,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                IsActive = true,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.EmployeeAttendancePolicies.AddRangeAsync(entities, ct);
            await _db.SaveChangesAsync(ct);

            foreach (var e in entities)
            {
                await _audit.AddAsync("EmployeeAttendancePolicies", e.MappingId.ToString(),
                    null, e, "[CREATE] Assign Employee attendance policy", createdBy, ct);
            }

            await tx.CommitAsync(ct);
            return entities;
        }

        public async Task<EmployeeAttendancePolicy> UpdateAsync(
            int id, EmployeeAttendancePolicyUpdateDto dto, int editedBy, CancellationToken ct = default)
        {
            var entity = await _db.EmployeeAttendancePolicies.FirstOrDefaultAsync(x => x.MappingId == id, ct)
                         ?? throw new InvalidOperationException("EmployeePolicy not found.");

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

        public async Task DeleteAsync(int id, int editedBy, CancellationToken ct = default)
        {
            var entity = await _db.EmployeeAttendancePolicies.FirstOrDefaultAsync(x => x.MappingId == id, ct)
                         ?? throw new InvalidOperationException("EmployeePolicy not found.");

            if (!entity.IsActive) return;

            var old = new { entity.MappingId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.EmployeeAttendancePolicies.Update(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("EmployeeAttendancePolicies", entity.MappingId.ToString(),
                old, new { entity.MappingId, entity.IsActive }, "[DELETE] Employee attendance policy", editedBy, ct);

            await tx.CommitAsync(ct);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, CancellationToken ct = default)
        {
            var entity = await _db.EmployeeAttendancePolicies.FirstOrDefaultAsync(x => x.MappingId == id, ct)
                         ?? throw new InvalidOperationException("EmployeePolicy not found.");

            var old = new { entity.MappingId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.EmployeeAttendancePolicies.Update(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("EmployeeAttendancePolicies", entity.MappingId.ToString(),
                old, new { entity.MappingId, entity.IsActive }, "[ACTIVATE] Employee attendance policy" , editedBy, ct);

            await tx.CommitAsync(ct);
        }
    }
}
