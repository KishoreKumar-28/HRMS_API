using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendancePolicyService : IAttendancePolicyService
    {
        private readonly IAttendancePolicyRepository _repo;

        public AttendancePolicyService(IAttendancePolicyRepository repo)
        {
            _repo = repo;
        }

        public async Task<PagedResult<AttendancePolicyDto>> ListPagedAsync(
            Guid companyId, short branchId, bool? isActive, string? q,
            int page, int pageSize, CancellationToken ct = default)
        {
            Guard.Positive(page, nameof(page));
            Guard.Positive(pageSize, nameof(pageSize));
            AppLogger.Info($"AttendancePolicyService.ListPagedAsync | Company={companyId}, Branch={branchId}, Active={isActive}, Query={q}, Page={page}");

            var result = await _repo.ListPagedAsync(companyId, branchId, isActive, q, page, pageSize, ct);

            return new PagedResult<AttendancePolicyDto>(
               result.Page,
               result.PageSize,
               result.TotalCount,
               result.Items.Select(Map).ToList()
            );
        }

        public async Task<AttendancePolicyDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null : Map(entity);
        }

        public async Task<AttendancePolicyDto> CreateAsync(AttendancePolicyCreateDto dto, int createdBy, Guid companyId, short branchId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Name(dto.PolicyName, 100, nameof(dto.PolicyName));

            var name = dto.PolicyName.Trim();

            if (await _repo.ExistsByNameAsync(companyId, branchId, name, null, ct))
                throw new InvalidOperationException("Active record with same Policy Name already exists.");

            var entity = new AttendancePolicy
            {
                PolicyName = name,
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
                EnforceLateCheckinStrictly = dto.EnforceLateCheckinStrictly,
                EnforceEarlyCheckoutStrictly = dto.EnforceEarlyCheckoutStrictly,
                IsLocationRestricted = dto.IsLocationRestricted,
                IsAutoPresent = dto.IsAutoPresent,
                IsActive = true,
                CompanyId = companyId,
                BranchId = branchId,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.CreateAsync(entity, createdBy, ct);
            return Map(entity);
        }

        public async Task<AttendancePolicyDto> UpdateAsync(int id, AttendancePolicyUpdateDto dto, int editedBy, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Name(dto.PolicyName, 100, nameof(dto.PolicyName));

            var name = dto.PolicyName.Trim();

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Policy not found.");

            if (await _repo.ExistsByNameAsync(entity.CompanyId, (short)(entity.BranchId ?? 0), name, id, ct))
                throw new InvalidOperationException("Active record with same Policy Name already exists.");

            var old = new AttendancePolicy
            {
                PolicyId = entity.PolicyId,
                PolicyName = entity.PolicyName,
                Description = entity.Description,
                IsActive = entity.IsActive,
                EffectiveFrom = entity.EffectiveFrom,
                EffectiveTo = entity.EffectiveTo
            };

            entity.PolicyName = name;
            entity.Description = dto.Description;
            entity.IsActive = dto.IsActive;
            entity.EffectiveFrom = dto.EffectiveFrom;
            entity.EffectiveTo = dto.EffectiveTo;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            entity = await _repo.UpdateAsync(old, entity, editedBy, ct);
            return Map(entity);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Policy not found.");
            var old = new AttendancePolicy { PolicyId = entity.PolicyId, IsActive = entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.ActivateAsync(old, entity, editedBy, ct);
        }

        public async Task DeleteAsync(int id, int editedBy, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Policy not found.");
            if (!entity.IsActive) return;

            var old = new AttendancePolicy { PolicyId = entity.PolicyId, IsActive = entity.IsActive };

            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(old, entity, editedBy, ct);
        }

        private static AttendancePolicyDto Map(AttendancePolicy e) =>
            new AttendancePolicyDto(
                e.PolicyId, e.PolicyName, e.Description,
                e.StandardWorkingHours, e.MinWorkingHours, e.MaxWorkingHours,
                e.BreakTime, e.IsBreakDeductible,
                e.GracePeriodMinutes, e.MaxLateAllowedMinutes, e.EarlyGoingAllowedMinutes,
                e.OvertimeStartsAfter, e.OvertimeMultiplier, e.MaxOvertimeHours,
                e.WeekendOvertimeMultiplier, e.HolidayOvertimeMultiplier, e.HalfDayThresholdHours,
                e.EnforceLateCheckinStrictly, e.EnforceEarlyCheckoutStrictly, e.IsLocationRestricted, e.IsAutoPresent,
                e.IsActive, e.EffectiveFrom, e.EffectiveTo,
                e.CreatedBy, e.EditedBy, e.CreatedAt, e.EditedAt
            );
    }
}
