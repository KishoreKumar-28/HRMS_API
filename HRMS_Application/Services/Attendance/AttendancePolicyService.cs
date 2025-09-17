using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendancePolicyService : IAttendancePolicyService
    {
        private readonly IAttendancePolicyRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly HRMSDbContext _db;

        public AttendancePolicyService(IAttendancePolicyRepository repo, IAuditRepository audit, HRMSDbContext db)
        {
            _repo = repo;
            _audit = audit;
            _db = db;
        }

        public async Task<IReadOnlyList<AttendancePolicyDto>> ListAsync(Guid companyId, short branchId, bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Listing Policies. Company={companyId}, Branch={branchId}, Active={isActive}, Q={q}");
            var list = await _repo.ListAsync(companyId, branchId, isActive, q, ct);
            return list.Select(Map).ToList();
        }

        public async Task<AttendancePolicyDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null : Map(entity);
        }

        public async Task<AttendancePolicyDto> CreateAsync(AttendancePolicyCreateDto dto, int createdBy, Guid companyId, short branchId, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.PolicyName, 100, nameof(dto.PolicyName));

            var entity = new AttendancePolicy
            {
                PolicyName = dto.PolicyName,
                Description = dto.Description,
                StandardWorkingHours = dto.StandardWorkingHours,
                MinWorkingHours = dto.MinWorkingHours,
                MaxWorkingHours = dto.MaxWorkingHours,
                BreakTime = dto.BreakTime,
                IsBreakDeductible = dto.IsBreakDeductible,
                GracePeriodMinutes = dto.GracePeriodMinutes,
                MaxLateAllowedMinutes = dto.MaxLateAllowedMinutes,
                EarlyGoingAllowedMinutes = dto.EarlyGoingAllowedMinutes,
                OvertimeStartsAfter = dto.OvertimeStartsAfter,
                OvertimeMultiplier = dto.OvertimeMultiplier,
                MaxOvertimeHours = dto.MaxOvertimeHours,
                WeekendOvertimeMultiplier = dto.WeekendOvertimeMultiplier,
                HolidayOvertimeMultiplier = dto.HolidayOvertimeMultiplier,
                HalfDayThresholdHours = dto.HalfDayThresholdHours,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                IsActive = true,
                CompanyId = companyId,
                BranchId = branchId,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            AppLogger.Info($"[Service] Creating Policy {dto.PolicyName}, By={createdBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.CreateAsync(entity, ct);

            await _audit.AddAsync("AttendancePolicies", entity.PolicyId.ToString(), null, entity, $"[CREATE] {reasonText}", createdBy, ct);
            await tx.CommitAsync(ct);

            return Map(entity);
        }

        public async Task<AttendancePolicyDto> UpdateAsync(int id, AttendancePolicyUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Policy not found.");
            var old = new { entity.PolicyName, entity.Description, entity.IsActive, entity.EffectiveFrom, entity.EffectiveTo };

            entity.PolicyName = dto.PolicyName;
            entity.Description = dto.Description;
            entity.IsActive = dto.IsActive;
            entity.EffectiveFrom = dto.EffectiveFrom;
            entity.EffectiveTo = dto.EffectiveTo;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            AppLogger.Info($"[Service] Updating Policy Id={id}, By={editedBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("AttendancePolicies", entity.PolicyId.ToString(), old, entity, $"[UPDATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);

            return Map(entity);
        }
        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Policy not found.");
            if (!entity.IsActive) return;

            var old = new { entity.PolicyId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            AppLogger.Warn($"[Service] Deleting Policy Id={id}, By={editedBy}");

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.DeleteAsync(entity, ct);

            await _audit.AddAsync("AttendancePolicies", entity.PolicyId.ToString(), old, new { entity.PolicyId, entity.IsActive }, $"[DELETE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"[Service] Activating Policy Id={id}, Active={active}, By={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Policy not found.");
            var old = new { entity.PolicyId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("AttendancePolicies", entity.PolicyId.ToString(),
                old, new { entity.PolicyId, entity.IsActive },
                $"[ACTIVATE] {reasonText.Trim()}", editedBy, ct);

            await tx.CommitAsync(ct);
        }


        private static AttendancePolicyDto Map(AttendancePolicy e) =>
            new AttendancePolicyDto(
                e.PolicyId, e.PolicyName, e.Description,
                e.StandardWorkingHours, e.MinWorkingHours, e.MaxWorkingHours,
                e.BreakTime, e.IsBreakDeductible,
                e.GracePeriodMinutes, e.MaxLateAllowedMinutes, e.EarlyGoingAllowedMinutes,
                e.OvertimeStartsAfter, e.OvertimeMultiplier, e.MaxOvertimeHours,
                e.WeekendOvertimeMultiplier, e.HolidayOvertimeMultiplier, e.HalfDayThresholdHours,
                e.IsActive, e.EffectiveFrom, e.EffectiveTo,
                e.CreatedBy, e.EditedBy, e.CreatedAt, e.EditedAt
            );
    }
}
