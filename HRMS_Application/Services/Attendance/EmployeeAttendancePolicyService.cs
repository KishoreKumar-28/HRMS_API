using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Context;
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
        private readonly HRMSDbContext _db;

        public EmployeeAttendancePolicyService(
            IEmployeeAttendancePolicyRepository repo,
            IAuditRepository audit,
            HRMSDbContext db)
        {
            _repo = repo;
            _audit = audit;
            _db = db;
        }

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
            var result = await _repo.ListAsync(userId, companyId, branchId, isActive, search, pageNumber, pageSize, ct);
            var dtoList = result.Items.Select(Map).ToList();

            return new PagedResult<EmployeeAttendancePolicyDto>(
                result.Page,
                result.PageSize,
                result.TotalCount,
                dtoList);
        }

        public async Task<IReadOnlyList<EmployeeAttendancePolicyDto>> CreateAsync(
            EmployeeAttendancePolicyCreateDto dto,
            int createdBy,
            string reasonText,
            Guid companyId,
            short branchId,
            CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.PolicyId, nameof(dto.PolicyId));
            Guard.Reason(reasonText);

            var entities = await _repo.CreateBulkAsync(dto, createdBy, reasonText, companyId, branchId, ct);
            return entities.Select(Map).ToList();
        }

        public async Task<EmployeeAttendancePolicyDto> UpdateAsync(
            int id, EmployeeAttendancePolicyUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Reason(reasonText);

            var updated = await _repo.UpdateAsync(id, dto, editedBy, reasonText, ct);
            return Map(updated);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Reason(reasonText);

            await _repo.DeleteAsync(id, editedBy, reasonText, ct);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Reason(reasonText);

            await _repo.ActivateAsync(id, active, editedBy, reasonText, ct);
        }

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

    }
}
