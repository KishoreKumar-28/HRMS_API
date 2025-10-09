using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using System.Text.Json;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeReferenceRepository;
using HRMS_Application.Interfaces.UserManagement.EmployeeReferenceService;

namespace HRMS_Application.Services.UserManagement.EmployeeReferenceService
{
    public sealed class EmployeeReferenceService : IEmployeeReferenceService
    {
        private readonly IEmployeeReferenceRepository _repo;
        private readonly IAuditRepository _audit;

        public EmployeeReferenceService(IEmployeeReferenceRepository repo, IAuditRepository audit)
        {
            _repo = repo;
            _audit = audit;
        }

        public async Task AddEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(userId, nameof(userId));

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct)
                               ?? throw new InvalidOperationException("Pending status not found.");

            var entity = new EmployeeReference
            {
                UserId = dto.UserId,
                ReferrerName = dto.ReferrerName,
                CompanyCollegeName = dto.CompanyCollegeName,
                Designation = dto.Designation,
                Address = dto.Address,
                PhoneNo = dto.PhoneNo,
                StatusId = pendingStatus.StatusId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            await _repo.AddAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeReference,
                entity.ReferenceId.ToString(),
                null,
                entity,
                "New Employee Reference Added",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeReferenceService.Add | User={userId} Referrer={dto.ReferrerName}");
        }

        public async Task UpdateEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive((int)dto.ReferenceId, nameof(dto.ReferenceId));

            var entity = await _repo.GetByIdAsync((int)dto.ReferenceId, ct)
                         ?? throw new KeyNotFoundException("Employee reference not found.");

            if (entity.UserId != userId)
                throw new UnauthorizedAccessException("You can only update your own references.");

            var oldValue = entity;

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct)
                               ?? throw new InvalidOperationException("Pending status not found.");

            entity.ReferrerName = dto.ReferrerName;
            entity.CompanyCollegeName = dto.CompanyCollegeName;
            entity.Designation = dto.Designation;
            entity.Address = dto.Address;
            entity.PhoneNo = dto.PhoneNo;
            entity.EditedBy = userId;
            entity.StatusId = pendingStatus.StatusId;
            entity.UserId = dto.UserId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeReference,
                entity.ReferenceId.ToString(),
                oldValue,
                entity,
               dto.ReasonToEdit ?? "Employee Reference Updated",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeReferenceService.Update | Id={dto.ReferenceId} User={userId}");
        }

        public async Task DeleteEmployeeReference(int referenceId, int userId, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(referenceId, nameof(referenceId));

            var entity = await _repo.GetByIdAsync(referenceId, ct)
                         ?? throw new KeyNotFoundException("Employee reference not found.");

            if (entity.UserId != userId)
                throw new UnauthorizedAccessException("You can only delete your own references.");

            var oldValue = entity;

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeReference,
                entity.ReferenceId.ToString(),
                oldValue,
                entity,
                string.IsNullOrWhiteSpace(reasonText) ? "Employee Reference Deleted (Soft Delete)" : reasonText,
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Warn($"EmployeeReferenceService.Delete | Id={referenceId} User={userId}");
        }

        public async Task UpdateEmployeeReferenceStatus(int referenceId, int statusId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(referenceId, nameof(referenceId));
            Guard.Positive(statusId, nameof(statusId));

            var entity = await _repo.GetByIdAsync(referenceId, ct)
                         ?? throw new KeyNotFoundException("Employee reference not found.");

            var oldValue = entity;

            entity.StatusId = statusId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeReference,
                entity.ReferenceId.ToString(),
                oldValue,
                entity,
                $"Employee Reference Status Updated to {statusId}",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"EmployeeReferenceService.UpdateStatus | Id={referenceId} Status={statusId} User={userId}");
        }
     
        // for hr and own use
        public async Task<PagedResult<EmployeeReferenceGetDto>> GetEmployeeReferencesAsync(
            int userId,
            int? referenceId = null,
            int? targetUserId = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null,
            Guid? companyId = null,
            short? branchId = null,
            CancellationToken ct = default)
        {
            var (entities, totalCount) = await _repo.GetByUserAsync(
                userId, referenceId, targetUserId, searchText, pageNo, pageSize, companyId, branchId, ct);

            var dtos = entities.Select(e => new EmployeeReferenceGetDto
            {
                ReferenceId = e.ReferenceId,
                ReferrerName = e.ReferrerName,
                CompanyCollegeName = e.CompanyCollegeName,
                Designation = e.Designation,
                Address = e.Address,
                PhoneNo = e.PhoneNo,
                StatusId = e.StatusId,
                StatusName = e.Status?.StatusAction,
                CreatedByName = e.CreatedByNavigation?.UserName,
                EditedByName = e.EditedByNavigation?.UserName,
                UserName = e.User?.UserName,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt,
                EditedAt = e.EditedAt
            });

            return new PagedResult<EmployeeReferenceGetDto>
            {
                Items = dtos.ToList(),
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }
    }
}
