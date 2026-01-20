using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class EmployeeFamilyService : IEmployeeFamilyService
    {
        private readonly IEmployeeFamilyData _repo;
        private readonly IAuditRepository _auditRepository;
        private readonly HRMSDbContext _context;
        private readonly INotificationService _notificationService;
        private readonly IUserManagementService _userRepo;
        private readonly CurrentUserAccessor _user;
        public EmployeeFamilyService(IEmployeeFamilyData employeeFamilyRepo, IAuditRepository auditRepository, CurrentUserAccessor currentUserAccessor, IUserManagementService userManagementService, HRMSDbContext context, INotificationService notificationService)
        {
            _repo = employeeFamilyRepo;
            _auditRepository = auditRepository;
            _context = context;
            _notificationService = notificationService;
            _user = currentUserAccessor;
            _userRepo = userManagementService;
        }

        public async Task<PagedResult<EmployeeFamilyDto>> GetEmployeeFamiliesAsync(
      int loggedInUserId,
      int? targetUserId = null,
      int? employeeFamilyId = null,
      bool? isActive = null,
      string? searchText = null,
      int pageNo = 1,
      int pageSize = 10,
      Guid? companyId = null,
      short? branchId = null,
      CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching EmployeeFamilies. LoggedInUserId={loggedInUserId}, CompanyId={companyId}, BranchId={branchId}");


            var (entities, totalCount) = await _repo.GetEmployeeFamiliesAsync(
                userId: loggedInUserId,
                targetUserId: targetUserId,
                employeeFamilyId: employeeFamilyId,
                isActive: isActive,
                searchText: searchText,
                pageNo: pageNo,
                pageSize: pageSize,
                companyId: companyId,
                branchId: branchId,
                ct: ct);


            var result = entities.Select(f => new EmployeeFamilyDto
            {
                FamilyId = f.FamilyId,
                UserId = f.UserId,
                MemberName = f.MemberName,
                Relationship = f.Relationship,
                DateOfBirth = f.DateOfBirth,
                Occupation = f.Occupation,
                IncomePerAnnum = f.IncomePerAnnum,
                NomineeForPf = f.NomineeForPf,
                PfsharePercentage = f.PfsharePercentage,
                NomineeForGratuity = f.NomineeForGratuity,
                GratuitySharePercentage = f.GratuitySharePercentage,
                StatusId = f.StatusId,
                StatusName = f.Status?.StatusAction,
                IsActive = f.IsActive,
                CreatedBy = f.CreatedBy,
                CreatedByName = f.CreatedByNavigation?.UserName,
                EditedBy = f.EditedBy,
                EditedByName = f.EditedByNavigation?.UserName,
                CreatedAt = f.CreatedAt,
                EditedAt = f.EditedAt,
                ReasonId = f.ReasonId
            }).ToList();

            AppLogger.Debug($"[Service] Retrieved {result.Count} employee families. TotalCount={totalCount}");

            return new PagedResult<EmployeeFamilyDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<bool> CreateEmployeeFamilyAsync(
         EmployeeFamilyInDto dto,
         int loggedInUserId,
         CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(loggedInUserId, nameof(loggedInUserId));
            var pfShare=await _repo.GetEmployeePFShare(dto.UserId, ct);
            if (dto.NomineeForPf == true && dto.PfsharePercentage.HasValue)
            {
                if (pfShare + dto.PfsharePercentage.Value > 100)
                {
                    throw new ArgumentException("Total PF share percentage exceeds 100% for the employee.");
                }
            }
            var gratuityShare = await _repo.GetEmployeeGratuityShare(dto.UserId, ct);
            if (dto.NomineeForGratuity == true && dto.GratuitySharePercentage.HasValue)
            {
                if (gratuityShare + dto.GratuitySharePercentage.Value > 100)
                {
                    throw new ArgumentException("Total Gratuity share percentage exceeds 100% for the employee.");
                }
            }
            // Get Pending status
            var pendingStatus = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == StatusConstants.Pending, ct)
                ?? throw new Exception("Pending status not found.");

            // Create entity
            var entity = new EmployeeFamily
            {
                UserId = dto.UserId,
                MemberName = dto.MemberName,
                Relationship = dto.Relationship,
                DateOfBirth = dto.DateOfBirth.HasValue
                    ? DateTime.SpecifyKind(dto.DateOfBirth.Value, DateTimeKind.Utc)
                    : (DateTime?)null,
                Occupation = dto.Occupation,
                IncomePerAnnum = dto.IncomePerAnnum,
                NomineeForPf = dto.NomineeForPf,
                PfsharePercentage = dto.PfsharePercentage,
                NomineeForGratuity = dto.NomineeForGratuity,
                GratuitySharePercentage = dto.GratuitySharePercentage,
                StatusId = pendingStatus.StatusId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = loggedInUserId
            };

            await _repo.AddAsync(entity, ct);

            // Audit snapshot WITHOUT navigation properties
            var auditId = await _auditRepository.AddAsync(
                TableConstants.EmployeeFamily,
                entity.FamilyId.ToString(),
                oldValue: null,
                newValue: new
                {
                    entity.FamilyId,
                    entity.UserId,
                    entity.MemberName,
                    entity.Relationship,
                    entity.DateOfBirth,
                    entity.Occupation,
                    entity.IncomePerAnnum,
                    entity.NomineeForPf,
                    entity.PfsharePercentage,
                    entity.NomineeForGratuity,
                    entity.GratuitySharePercentage,
                    entity.StatusId,
                    entity.IsActive,
                    entity.CreatedAt,
                    entity.CreatedBy
                },
                reasonText: "New Employee Family Record Added",
                loggedInUserId,
                ct
            );
            // Update reason Id
            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            // Fetch created user
            var createdByUser = await _userRepo.GetUserByIdAsync(loggedInUserId, ct)
                ?? throw new KeyNotFoundException("Created by user not found.");

            var companyId = createdByUser.CompanyId;
            var branchId = createdByUser.BranchId;

            // Get HR users
            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    companyId,
                    branchId,
                    ModuleConstants.UserManagement,
                    ModuleConstants.EmployeeFamily,
                    hrUserIds,
                    "New Employee Family Submitted",
                    $"{createdByUser.UserName} has submitted new family details for '{entity.MemberName}' which require HR review.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    entity.FamilyId.ToString(),
                    ct
                );
            }

            return true;
        }

        public async Task<bool> UpdateEmployeeFamilyAsync(
      EmployeeFamilyUpdateDto dto,
      int loggedInUserId,
      CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(loggedInUserId, nameof(loggedInUserId));

            // 1 Fetch existing record
            var entity = await _repo.GetByIdAsync(dto.FamilyId, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Family record {dto.FamilyId} not found.");
            var pfShare = await _repo.GetEmployeePFShareExceptFamilyId(entity.UserId, dto.FamilyId, ct);
            if (dto.NomineeForPf == true && dto.PfsharePercentage.HasValue)
            {
                if (pfShare + dto.PfsharePercentage.Value > 100)
                {
                    throw new ArgumentException("Total PF share percentage exceeds 100% for the employee.");
                }
            }
            var gratuityShare = await _repo.GetEmployeeGratuityShareExceptFamilyId(entity.UserId, dto.FamilyId, ct);
            if (dto.NomineeForGratuity == true && dto.GratuitySharePercentage.HasValue)
            {
                if (gratuityShare + dto.GratuitySharePercentage.Value > 100)
                {
                    throw new ArgumentException("Total Gratuity share percentage exceeds 100% for the employee.");
                }
            }

            // 1.1 Build cycle-free old snapshot
            var oldSnapshot = new
            {
                entity.FamilyId,
                entity.MemberName,
                entity.Relationship,
                entity.DateOfBirth,
                entity.Occupation,
                entity.IncomePerAnnum,
                entity.NomineeForPf,
                entity.PfsharePercentage,
                entity.NomineeForGratuity,
                entity.GratuitySharePercentage,
                entity.StatusId,
                entity.ReasonId,
                entity.EditedBy,
                entity.EditedAt
            };

            // 2 Apply updates
            entity.MemberName = dto.MemberName;
            entity.Relationship = dto.Relationship;
            entity.DateOfBirth = dto.DateOfBirth.HasValue
                ? DateTime.SpecifyKind(dto.DateOfBirth.Value, DateTimeKind.Utc)
                : entity.DateOfBirth;
            entity.Occupation = dto.Occupation;
            entity.IncomePerAnnum = dto.IncomePerAnnum;
            entity.NomineeForPf = dto.NomineeForPf;
            entity.PfsharePercentage = dto.PfsharePercentage;
            entity.NomineeForGratuity = dto.NomineeForGratuity;
            entity.GratuitySharePercentage = dto.GratuitySharePercentage;
            entity.EditedBy = loggedInUserId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            // 2.1 Create cycle-free new snapshot
            var newSnapshot = new
            {
                entity.FamilyId,
                entity.MemberName,
                entity.Relationship,
                entity.DateOfBirth,
                entity.Occupation,
                entity.IncomePerAnnum,
                entity.NomineeForPf,
                entity.PfsharePercentage,
                entity.NomineeForGratuity,
                entity.GratuitySharePercentage,
                entity.StatusId,
                entity.ReasonId,
                entity.EditedBy,
                entity.EditedAt
            };

            // 3 Audit logging (cycle-free)
            var reasonId = await _auditRepository.AddAsync(
                TableConstants.EmployeeFamily,
                entity.FamilyId.ToString(),
                oldSnapshot,
                newSnapshot,
                dto.ReasonToEdit ?? "Employee Family Details Updated",
                loggedInUserId,
                ct
            );

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            // 4 Fetch the user who edited the record
            var editedByUser = await _userRepo.GetUserByIdAsync(loggedInUserId, ct)
                ?? throw new KeyNotFoundException("Edited by user not found.");

            var companyId = editedByUser.CompanyId;
            var branchId = editedByUser.BranchId;

            // 5 Fetch HR users
            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    companyId,
                    branchId,
                    ModuleConstants.UserManagement,
                    ModuleConstants.EmployeeFamily,
                    hrUserIds,
                    "Employee Family Details Updated",
                    $"{editedByUser.UserName} has updated family member details for '{entity.MemberName}'.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    entity.FamilyId.ToString(),
                    ct
                );

                AppLogger.Info(
                    $"[UpdateEmployeeFamily] Notification sent to HR for FamilyId={entity.FamilyId}."
                );
            }
            else
            {
                AppLogger.Warn("[UpdateEmployeeFamily] No HR users found for notification.");
            }

            AppLogger.Info(
                $"[UpdateEmployeeFamily] Employee family updated successfully. FamilyId={entity.FamilyId}"
            );

            return true;
        }




        public async Task<bool> DeleteEmployeeFamilyAsync(int familyId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(familyId, ct);
            if (entity == null) throw new KeyNotFoundException($"Family record {familyId} not found.");

            var oldSnapshot = entity;

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(entity, ct);
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeFamily),
                entity.FamilyId.ToString(),
                oldSnapshot,
                entity,
                reasonText ?? "Soft deleted employee family record",
                deletedBy,
                ct
            );

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }
        public async Task UpdateEmployeeFamilyStatus(
      int familyId,
      int statusId,
      int userId,
      CancellationToken ct = default)
        {
            Guard.Positive(familyId, nameof(familyId));
            Guard.Positive(statusId, nameof(statusId));
            Guard.Positive(userId, nameof(userId));

            // Fetch record
            var family = await _repo.GetByIdAsync(familyId, ct)
                ?? throw new KeyNotFoundException("Employee family record not found.");

            // Fetch status details
            var newStatus = await _repo.GetStatusById(statusId, ct)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found.");

            var pendingStatus = await _repo.GetStatusByAction(StatusConstants.Pending, ct);
            var approvedStatus = await _repo.GetStatusByAction(StatusConstants.Approved, ct);
            var rejectedStatus = await _repo.GetStatusByAction(StatusConstants.Rejected, ct);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
                throw new Exception("Status configuration missing for Pending/Approved/Rejected.");

            // Validate transitions
            if (family.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // valid
            }
            else if (family.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // valid
            }
            else if (family.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("Record is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {family.StatusId} to {newStatus.StatusId}.");
            }

            // Audit snapshot
            var oldValue = new
            {
                family.FamilyId,
                family.UserId,
                family.MemberName,
                family.Relationship,
                family.StatusId,
                family.CreatedAt,
                family.EditedAt,
                family.EditedBy
            };

            // Update entity
            family.StatusId = newStatus.StatusId;
            family.EditedBy = userId;
            family.EditedAt = DateTime.UtcNow;

            var newValue = new
            {
                family.FamilyId,
                family.UserId,
                family.MemberName,
                family.Relationship,
                family.StatusId,
                family.CreatedAt,
                family.EditedAt,
                family.EditedBy
            };

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                TableConstants.EmployeeFamily,
                family.FamilyId.ToString(),
                oldValue,
                newValue,
                $"{newStatus.StatusAction} Employee Family Record",
                userId,
                ct);

            family.ReasonId = auditId;

            await _repo.UpdateEmployeeFamilyStatus(family.FamilyId, newStatus.StatusId, userId, ct);

            // User who owns the record
            var familyOwner = await _userRepo.GetUserByIdAsync(family.UserId, ct)
                ?? throw new KeyNotFoundException("Employee (owner) not found.");

            // User who updated the status
            var updatedByUser = await _userRepo.GetUserByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("UpdatedBy user not found.");

            var companyId = updatedByUser.CompanyId;
            var branchId = updatedByUser.BranchId;

            // Prepare final notification message
            string notifTitle = $"Family Details {newStatus.StatusAction}";
            string notifMessage =
                $"{updatedByUser.UserName} has {newStatus.StatusAction.ToLower()} family member details for '{family.MemberName}'.";
            string notifAction = NotificationActions.VIEW_PROFILE;

            // Send Notification (SAME STYLE as create/update)
            await _notificationService.SendNotificationsAsync(
                companyId,
                branchId,
                ModuleConstants.UserManagement,
                ModuleConstants.FamilyDetailsHrApproval,
                new List<int> { familyOwner.UserId },
                notifTitle,
                notifMessage,
                notifAction,
                family.FamilyId.ToString(),
                ct
            );

            AppLogger.Info(
                $"[UpdateEmployeeFamilyStatus] Notification sent to UserId={familyOwner.UserId} for FamilyId={family.FamilyId}");
        }

    }
}
