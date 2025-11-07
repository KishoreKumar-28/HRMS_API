using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.EmployeeReferenceService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement.EmployeeReferenceRepository;
using System.Text.Json;

namespace HRMS_Application.Services.UserManagement.EmployeeReferenceService
{
    public sealed class EmployeeReferenceService : IEmployeeReferenceService
    {
        private readonly IEmployeeReferenceRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _user;
        private readonly INotificationService _notificationService;
        private readonly IUserManagementService _userRepo;

        public EmployeeReferenceService(IEmployeeReferenceRepository repo, IAuditRepository audit, CurrentUserAccessor currentUserAccessor, INotificationService notificationService, IUserManagementService userManagementService)
        {
            _repo = repo;
            _audit = audit;
            _user = currentUserAccessor;
            _notificationService = notificationService;
            _userRepo = userManagementService;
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

            var createdByUser = await _userRepo.GetUserByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("Created by user not found.");

            var companyId = createdByUser.CompanyId;

            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.EmployeeReference, 
                ct
                );

            string notifTitle = config?.Title ?? "New Employee Reference Submitted";
            string notifMessage = config?.Description
                ?? $"{createdByUser.UserName} has submitted a new employee reference '{dto.ReferrerName}' for HR review.";
            string notifAction = config?.Action ?? NotificationActions.WORKFORCE_PENDING_APPROVALS;

            
            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    hrUserIds,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.ReferenceId.ToString(),
                    ct
                );

                AppLogger.Info($"[AddEmployeeReference] Notification sent to HR users for reference '{dto.ReferrerName}'.");
            }
            else
            {
                AppLogger.Warn("[AddEmployeeReference] No HR users found for notification.");
            }

            AppLogger.Info($"[AddEmployeeReference] Employee reference added successfully. ReferenceId={entity.ReferenceId}");

        }

        public async Task UpdateEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive((int)dto.ReferenceId, nameof(dto.ReferenceId));

            var entity = await _repo.GetByIdAsync((int)dto.ReferenceId, ct)
                         ?? throw new KeyNotFoundException("Employee reference not found.");
       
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

            var updatedByUser = await _userRepo.GetUserByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("Updated by user not found.");

            var companyId = updatedByUser.CompanyId;

            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.EmployeeReference,
                ct
            );
            
            string notifTitle = config?.Title ?? "Employee Reference Updated";
            string notifMessage = config?.Description
                ?? $"{updatedByUser.UserName} has updated the employee reference '{dto.ReferrerName}' for HR verification.";
            string notifAction = config?.Action ?? NotificationActions.WORKFORCE_PENDING_APPROVALS;

            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    hrUserIds,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.ReferenceId.ToString(),
                    ct
                );

                AppLogger.Info($"[UpdateEmployeeReference] Notification sent to HR users for updated reference '{dto.ReferrerName}'.");
            }
            else
            {
                AppLogger.Warn("[UpdateEmployeeReference] No HR users found for notification.");
            }

            AppLogger.Info($"[UpdateEmployeeReference] Employee reference updated successfully. ReferenceId={entity.ReferenceId} User={userId}");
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

            var newStatus = await _repo.GetStatusByIdAsync(statusId, ct)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct);
            var approvedStatus = await _repo.GetStatusByActionAsync("Approved", ct);
            var rejectedStatus = await _repo.GetStatusByActionAsync("Rejected", ct);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");

            if (entity.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // valid: Pending → Approved / Rejected
            }
            else if (entity.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // valid: Rejected → Approved
            }
            else if (entity.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The reference is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {entity.StatusId} to {newStatus.StatusId}.");
            }

            var oldValue = JsonSerializer.Serialize(new
            {
                entity.ReferenceId,
                entity.StatusId,
                entity.EditedBy,
                entity.EditedAt
            });

            entity.StatusId = newStatus.StatusId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(new
            {
                entity.ReferenceId,
                entity.StatusId,
                entity.EditedBy,
                entity.EditedAt
            });

            var auditId = await _audit.AddAsync(
                TableConstants.EmployeeReference,
                entity.ReferenceId.ToString(),
                oldValue,
                newValue,
                $"{newStatus.StatusAction} Employee Reference",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            var referenceOwner = await _userRepo.GetUserByIdAsync(entity.UserId, ct)
                ?? throw new KeyNotFoundException("Reference owner not found.");

            var updatedByUser = await _userRepo.GetUserByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("Updated by user not found.");

            var companyId = updatedByUser.CompanyId;

            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.EmployeeReferenceHrApprove, 
                ct
            );

            string notifTitle = config?.Title ?? $"Employee Reference {newStatus.StatusAction}";
            string notifMessage = config?.Description
                ?? $"Your employee reference '{entity.ReferrerName}' has been {newStatus.StatusAction.ToLower()} by {updatedByUser.UserName}.";
            string notifAction = config?.Action ?? NotificationActions.VIEW_PROFILE;

            await _notificationService.SendNotificationAsync(
                referenceOwner.UserId,
                notifTitle,
                notifMessage,
                notifAction,
                entity.ReferenceId.ToString(),
                ct
            );

            AppLogger.Info($"[UpdateEmployeeReferenceStatus] Notification sent to {referenceOwner.UserName} (UserId={referenceOwner.UserId})");
            AppLogger.Info($"[UpdateEmployeeReferenceStatus] ReferenceId={referenceId}, Status={newStatus.StatusAction}, UpdatedBy={userId}");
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
