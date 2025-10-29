using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;

namespace HRMS_Application.Services.Attendance
{
    public sealed class EmployeeAttendancePolicyService : IEmployeeAttendancePolicyService
    {
        private readonly IEmployeeAttendancePolicyRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly IAttendancePunchService _attendancePunchService;

        public EmployeeAttendancePolicyService(
            IEmployeeAttendancePolicyRepository repo,
            IAuditRepository audit,
            IAttendancePunchService attendancePunchService)
        {
            _repo = repo;
            _audit = audit;
            _attendancePunchService = attendancePunchService;
        }

        #region LIST

        public async Task<PagedResult<EmployeeAttendancePolicyDto>> ListAsync(
            int? userId,
            Guid companyId,
            short branchId,
            bool? isActive,
            string? search,
            int pageNumber,
            int pageSize,
            CancellationToken ct = default)
        {
            Guard.Positive(pageNumber, nameof(pageNumber));
            Guard.Positive(pageSize, nameof(pageSize));

            var result = await _repo.ListAsync(
                userId, companyId, branchId, isActive, search, pageNumber, pageSize, ct);

            var dtoList = result.Items.Select(Map).ToList();

            return new PagedResult<EmployeeAttendancePolicyDto>(
                result.Page,
                result.PageSize,
                result.TotalCount,
                dtoList);
        }

        #endregion

        #region CREATE

        public async Task<IReadOnlyList<EmployeeAttendancePolicyDto>> CreateAsync(
            EmployeeAttendancePolicyCreateDto dto,
            int createdBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.PolicyId, nameof(dto.PolicyId));

            var entities = await _repo.CreateBulkAsync(dto, createdBy, companyId, branchId, ct);
            foreach (var e in entities)
            {
                var today = DateOnly.FromDateTime(DateTime.UtcNow);
                var from = e.EffectiveFrom;
                var to = e.EffectiveTo.HasValue && e.EffectiveTo.Value < today ? e.EffectiveTo.Value : today;

                if (from <= today)
                {
                    AppLogger.Info($"[RecalcTrigger] Policy created → Recalculating attendance | User={e.UserId} | Range={from}→{to}");
                    await _attendancePunchService.RecalculateAttendanceAsync(e.UserId, from, to, ct);
                }
                else
                {
                    AppLogger.Info($"[RecalcTrigger] Policy effective date {from} is in the future; skipping recalculation for User={e.UserId}");
                }
            }
            return entities.Select(Map).ToList();
        }

        #endregion

        #region UPDATE

        public async Task<EmployeeAttendancePolicyDto> UpdateAsync(
            int id,
            EmployeeAttendancePolicyUpdateDto dto,
            int editedBy,
            Guid companyId,
            short branchId,
            CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));

            var updated = await _repo.UpdateAsync(id, dto, editedBy, companyId, branchId, ct);

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var from = updated.EffectiveFrom;
            var to = updated.EffectiveTo.HasValue && updated.EffectiveTo.Value < today ? updated.EffectiveTo.Value : today;

            if (from <= today)
            {
                AppLogger.Info($"[RecalcTrigger] Policy updated → Recalculating attendance | User={updated.UserId} | Range={from}→{to}");
                await _attendancePunchService.RecalculateAttendanceAsync(updated.UserId, from, to, ct);
            }
            else
            {
                AppLogger.Info($"[RecalcTrigger] Policy updated but effective date {from} is in the future; skipping recalculation for User={updated.UserId}");
            }

            return Map(updated);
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
            Guard.Positive(id, nameof(id));
            await _repo.DeleteAsync(id, editedBy, companyId, branchId, ct);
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
            Guard.Positive(id, nameof(id));
            await _repo.ActivateAsync(id, active, editedBy, companyId, branchId, ct);
        }

        #endregion

        #region PRIVATE MAPPER

        private static EmployeeAttendancePolicyDto Map(EmployeeAttendancePolicy e) =>
            new EmployeeAttendancePolicyDto(
                e.MappingId,
                e.UserId,
                e.User?.EmployeeCode ?? string.Empty,
                e.User?.UserName ?? string.Empty,
                e.PolicyId,
                e.Policy?.PolicyName ?? string.Empty,
                e.EffectiveFrom,
                e.EffectiveTo,
                e.IsActive,
                e.CreatedBy,
                e.EditedBy,
                e.CreatedAt,
                e.EditedAt
            );

        #endregion
    }
}
