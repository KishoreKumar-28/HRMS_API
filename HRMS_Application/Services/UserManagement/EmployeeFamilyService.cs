using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class EmployeeFamilyService: IEmployeeFamilyService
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


        public async Task<bool> CreateEmployeeFamilyAsync(EmployeeFamilyInDto dto, int loggedInUserId, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var status = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Pending", ct)
                ?? throw new Exception("Pending status not found.");

            var entity = new EmployeeFamily
            {
                UserId = dto.UserId,
                MemberName = dto.MemberName,
                Relationship = dto.Relationship,
                DateOfBirth = DateTime.SpecifyKind((DateTime)dto.DateOfBirth, DateTimeKind.Utc),
                Occupation = dto.Occupation,
                IncomePerAnnum = dto.IncomePerAnnum,
                NomineeForPf = dto.NomineeForPf,
                PfsharePercentage = dto.PfsharePercentage,
                NomineeForGratuity = dto.NomineeForGratuity,
                GratuitySharePercentage = dto.GratuitySharePercentage,
                StatusId = status.StatusId,
                IsActive = true,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow,
            };

            await _repo.AddAsync(entity, ct);

            var auditData = new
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
                entity.CreatedBy,
                entity.CreatedAt
            };

            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeFamily),
                entity.FamilyId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(auditData),
                reasonText: "Created new employee family record",
                loggedInUserId,
                ct
            );

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);
            var createdByUser = await _userRepo.GetUserByIdAsync(loggedInUserId, ct)
                ?? throw new KeyNotFoundException("Created by user not found.");

            var companyId = createdByUser.CompanyId;

           
            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.EmployeeFamily,
                ct
            );

            string notifTitle = config?.Title ?? "New Employee Family Record Submitted";
            string notifMessage = config?.Description
                ?? $"{createdByUser.UserName} has added a new family member '{entity.MemberName}' for approval.";
            string notifAction = config?.Action ?? NotificationActions.WORKFORCE_PENDING_APPROVALS;

            
            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    hrUserIds,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.FamilyId.ToString(),
                    ct
                );

                AppLogger.Info($"[EmployeeFamily] Notification sent to HR users for new family record '{entity.MemberName}'.");
            }
            else
            {
                AppLogger.Warn("[EmployeeFamily] No HR users found for notification.");
            }

            AppLogger.Info($"[EmployeeFamily] Family record added successfully. FamilyId={entity.FamilyId}");

            return true;
        }



        public async Task<bool> UpdateEmployeeFamilyAsync(EmployeeFamilyUpdateDto dto, int userId, CancellationToken ct = default)
        {
            // 1 Fetch existing entity
            var entity = await _repo.GetByIdAsync(dto.FamilyId, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Family record {dto.FamilyId} not found.");

            // Snapshot for audit
            var oldSnapshot = new EmployeeFamily
            {
                FamilyId = entity.FamilyId,
                MemberName = entity.MemberName,
                Relationship = entity.Relationship,
                DateOfBirth = entity.DateOfBirth,
                Occupation = entity.Occupation,
                IncomePerAnnum = entity.IncomePerAnnum,
                NomineeForPf = entity.NomineeForPf,
                PfsharePercentage = entity.PfsharePercentage,
                NomineeForGratuity = entity.NomineeForGratuity,
                GratuitySharePercentage = entity.GratuitySharePercentage,
                StatusId = entity.StatusId,
                ReasonId = entity.ReasonId,
                EditedBy = entity.EditedBy,
                EditedAt = entity.EditedAt
            };

            // 2 Update entity values
            entity.MemberName = dto.MemberName;
            entity.Relationship = dto.Relationship;
            entity.DateOfBirth = DateTime.SpecifyKind(dto.DateOfBirth.Value, DateTimeKind.Utc);
            entity.Occupation = dto.Occupation;
            entity.IncomePerAnnum = dto.IncomePerAnnum;
            entity.NomineeForPf = dto.NomineeForPf;
            entity.PfsharePercentage = dto.PfsharePercentage;
            entity.NomineeForGratuity = dto.NomineeForGratuity;
            entity.GratuitySharePercentage = dto.GratuitySharePercentage;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);

            // 3 Save update
            await _repo.UpdateAsync(entity, ct);

            // 4 Audit log
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeFamily),
                entity.FamilyId.ToString(),
                oldSnapshot,
                new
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
                },
                dto.ReasonToEdit ?? "Employee Family Details Updated",
                userId
            );

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);
            var editedByUser = await _userRepo.GetUserByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("User not found.");

            var companyId = editedByUser.CompanyId;

          
            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.EmployeeFamily,
                ct
            );

            string notifTitle = config?.Title ?? "Employee Family Details Updated";
            string notifMessage = config?.Description
                ?? $"{editedByUser.UserName} has updated family member details for '{entity.MemberName}'.";
            string notifAction = config?.Action ?? NotificationActions.WORKFORCE_PENDING_APPROVALS;

         
            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

           
            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    hrUserIds,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.FamilyId.ToString(),
                    ct
                );

                AppLogger.Info($"[UpdateEmployeeFamily] Notification sent to HR users for FamilyId={entity.FamilyId}.");
            }
            else
            {
                AppLogger.Warn("[UpdateEmployeeFamily] No HR users found for notification.");
            }

            AppLogger.Info($"[UpdateEmployeeFamily] Employee family updated successfully. FamilyId={entity.FamilyId}");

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
     CancellationToken cancellationToken = default)
        {
            if (familyId <= 0)
                throw new ArgumentException("Invalid family ID.", nameof(familyId));

            if (statusId <= 0)
                throw new ArgumentException("Invalid status ID.", nameof(statusId));

            var family = await _repo.GetByIdAsync(familyId, cancellationToken);

            if (family == null)
                throw new KeyNotFoundException("Employee family record not found.");

            var newStatus = await _repo.GetStatusById(statusId, cancellationToken)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");

            var pendingStatus = await _repo.GetStatusByAction("Pending", cancellationToken);
            var approvedStatus = await _repo.GetStatusByAction("Approved", cancellationToken);
            var rejectedStatus = await _repo.GetStatusByAction("Rejected", cancellationToken);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");

            // Validate allowed transitions
            if (family.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // Pending → Approved / Rejected
            }
            else if (family.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // Rejected → Approved
            }
            else if (family.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The record is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {family.StatusId} to {newStatus.StatusId}.");
            }

            // Create a lightweight object for audit logging (no navigation properties → no cycles)
            var oldValue = JsonSerializer.Serialize(new
            {
                family.FamilyId,
                family.UserId,
                family.Relationship,
                family.MemberName,
                family.StatusId,
                family.CreatedAt,
                family.EditedAt,
                family.EditedBy
            });

            // Update entity
            family.StatusId = newStatus.StatusId;
            family.EditedBy = userId;
            family.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(new
            {
                family.FamilyId,
                family.UserId,
                family.Relationship,
                family.MemberName,
                family.StatusId,
                family.CreatedAt,
                family.EditedAt,
                family.EditedBy
            });

            // Audit log
            await _auditRepository.AddAsync(
                TableConstants.EmployeeFamily,
                family.FamilyId.ToString(),
                oldValue,
                newValue,
                $"{newStatus.StatusAction} Employee Family Record",
                userId);

            // Save status update
            await _repo.UpdateEmployeeFamilyStatus(familyId, statusId, userId, cancellationToken);
        }


    }
}
