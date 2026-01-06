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
using HRMS_Infrastructure.Interfaces.Masters;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Repository.Audit;
using HRMS_Infrastructure.Repository.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;


namespace HRMS_Application.Services.UserManagement
{
    public class PreviousEmploymentService : IPreviousEmploymentService
    {
        private readonly IPreviousEmployment _repo;
        private readonly IAuditRepository _auditRepo;
       private readonly HRMSDbContext _context;
        private readonly IStatusRepository _statusRepository;
        private readonly IMasterRepo _masterRepo;
        private readonly CurrentUserAccessor _user;
        private readonly INotificationService _notificationService;
        private readonly IUserManagementService _userRepo;
        public PreviousEmploymentService(IPreviousEmployment previousEmploymentRepo, IAuditRepository auditRepository, HRMSDbContext context,IStatusRepository statusRepository,IMasterRepo masterRepo, CurrentUserAccessor currentUserAccessor, INotificationService notificationService, IUserManagementService userManagementService)
        {
            _repo = previousEmploymentRepo;
            _auditRepo = auditRepository;
           _context = context;
            _statusRepository = statusRepository;
            _masterRepo = masterRepo;
            _user = currentUserAccessor;
            _notificationService = notificationService;
            _userRepo = userManagementService;
        }

        public async Task<PagedResult<PreviousEmploymentDto>> GetPreviousEmploymentsAsync(
        int loggedInUserId,
        int? userId = null,
        int? previousEmploymentId = null,
        int? roleId = null,
        int? designationId = null,
        bool? isActive = null,
        string? searchText = null,
        int pageNo = 1,
        int pageSize = 10,
        Guid? companyId = null,
        short? branchId = null,
        CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching PreviousEmployments. LoggedInUserId={loggedInUserId}, " +
                            $"UserId={userId}, PreviousEmploymentId={previousEmploymentId}, RoleId={roleId}, " +
                            $"DesignationId={designationId}, IsActive={isActive}, CompanyId={companyId}, BranchId={branchId}, " +
                            $"SearchText={searchText}, PageNo={pageNo}, PageSize={pageSize}");

            var (entities, totalCount) = await _repo.GetAsync(
                userId, roleId, designationId, isActive, pageNo, pageSize, companyId, branchId, ct);

            // Filter by userId for basic users
            if (!userId.HasValue)
            {
                entities = entities.Where(p => p.UserId == loggedInUserId || p.UserId != 0).ToList();
                totalCount = entities.Count();
            }

            // Filter by previousEmploymentId
            if (previousEmploymentId.HasValue)
            {
                entities = entities.Where(p => p.Id == previousEmploymentId.Value).ToList();
                totalCount = entities.Count();
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lowerSearch = searchText.Trim().ToLower();
                entities = entities.Where(p =>
                    (p.CompanyName != null && p.CompanyName.ToLower().Contains(lowerSearch)) ||
                    (p.FunctionalArea != null && p.FunctionalArea.ToLower().Contains(lowerSearch)) ||
                    (p.Location != null && p.Location.ToLower().Contains(lowerSearch)) ||
                    (p.Role?.RoleName != null && p.Role.RoleName.ToLower().Contains(lowerSearch)) ||
                    (p.Designation?.DesignationName != null && p.Designation.DesignationName.ToLower().Contains(lowerSearch)) ||
                    (p.CreatedByNavigation?.UserName != null && p.CreatedByNavigation.UserName.ToLower().Contains(lowerSearch)) ||
                    (p.EditedByNavigation?.UserName != null && p.EditedByNavigation.UserName.ToLower().Contains(lowerSearch))
                ).ToList();
                totalCount = entities.Count();
            }

            // Map to DTO
            var result = entities.Select(p => new PreviousEmploymentDto
            {
                Id = p.Id,
                UserId = p.UserId,
                CompanyName = p.CompanyName,
                FromDate = p.FromDate,
                ToDate = p.ToDate,
                RoleId = p.RoleId,
                RoleName = p.Role?.RoleName,
                DesignationId = p.DesignationId,
                DesignationName = p.Designation?.DesignationName,
                Salary = p.Salary,
                FunctionalArea = p.FunctionalArea,
                Location = p.Location,
                Others = p.Others,
                StatusId = p.StatusId,
                StatusName = p.Status?.StatusAction,
                IsActive = p.IsActive,
                CreatedBy = p.CreatedBy,
                CreatedByName = p.CreatedByNavigation?.UserName ?? string.Empty,
                EditedBy = p.EditedBy,
                EditedByName = p.EditedByNavigation?.UserName,
                CreatedAt = p.CreatedAt,
                EditedAt = p.EditedAt,
                ReasonId = p.ReasonId
            });

            AppLogger.Debug($"[Service] Retrieved {result.Count()} previous employments. TotalCount={totalCount}");

            return new PagedResult<PreviousEmploymentDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<bool> CreatePreviousEmploymentAsync(
     PreviousEmploymentInDto dto,
     int userId,
     CancellationToken ct = default)
        {
            // 1. Get Pending status
            var status = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == StatusConstants.Pending, ct)
                ?? throw new Exception("Pending status not found.");

            // Determine the target user
            var effectiveUserId = dto.UserId > 0 ? dto.UserId : userId;

            // 2. Create entity
            var entity = new PreviousEmployment
            {
                UserId = effectiveUserId,
                CompanyName = dto.CompanyName,
                FromDate = dto.FromDate,
                ToDate = dto.ToDate,
                RoleId = dto.RoleId,
                DesignationId = dto.DesignationId,
                Salary = dto.Salary,
                FunctionalArea = dto.FunctionalArea,
                Location = dto.Location,
                Others = dto.Others,
                StatusId = status.StatusId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            // 3. Save entity
            await _repo.AddAsync(entity, ct);

            // 4. Create audit snapshot (navigation properties removed)
            var auditData = new
            {
                entity.Id,
                entity.UserId,
                entity.CompanyName,
                entity.FromDate,
                entity.ToDate,
                entity.RoleId,
                entity.DesignationId,
                entity.Salary,
                entity.FunctionalArea,
                entity.Location,
                entity.Others,
                entity.StatusId,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt
            };

            // 5. Add audit entry
            var reasonId = await _auditRepo.AddAsync(
                nameof(PreviousEmployment),
                entity.Id.ToString(),
                oldValue: null,
                newValue: auditData,
                reasonText: "Created new previous employment",
                userId,
                ct
            );

            // 6. Update ReasonId
            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

         
            var createdByUser = await _userRepo.GetUserByIdAsync(userId, ct)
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
                    ModuleConstants.PreviousEmployment,
                    hrUserIds,
                    "New Previous Employment Submitted",
                    $"{createdByUser.UserName} submitted previous employment details for review.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    entity.Id.ToString(),
                    ct
                );
            }
            return true;
        }



        public async Task<bool> UpdatePreviousEmploymentAsync(
      PreviousEmploymentUpdateDto dto,
      int userId,
      CancellationToken ct = default)
        {
            // 1 Fetch existing entity
            var entity = await _repo.GetByIdAsync(dto.Id, ct)
                         ?? throw new KeyNotFoundException($"Previous employment record {dto.Id} not found.");

            // 2 Audit: old snapshot
            var oldSnapshot = new
            {
                entity.Id,
                entity.CompanyName,
                entity.FromDate,
                entity.ToDate,
                entity.RoleId,
                entity.DesignationId,
                entity.Salary,
                entity.FunctionalArea,
                entity.Location,
                entity.Others,
                entity.StatusId,
                entity.ReasonId,
                entity.EditedBy,
                entity.EditedAt
            };

            // 3 Update fields
            entity.CompanyName = dto.CompanyName;
            entity.FromDate = dto.FromDate;
            entity.ToDate = dto.ToDate;
            entity.RoleId = dto.RoleId;
            entity.DesignationId = dto.DesignationId;
            entity.Salary = dto.Salary;
            entity.FunctionalArea = dto.FunctionalArea;
            entity.Location = dto.Location;
            entity.Others = dto.Others;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            // 4 Set status to Pending
            var pendingStatus = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == StatusConstants.Pending, ct)
                ?? throw new Exception("Pending status not found.");

            entity.StatusId = pendingStatus.StatusId;

            // 5 Save entity
            await _repo.UpdateAsync(entity, ct);

            // 6 Audit new snapshot
            var reasonId = await _auditRepo.AddAsync(
                nameof(PreviousEmployment),
                entity.Id.ToString(),
                oldSnapshot,
                new
                {
                    entity.Id,
                    entity.CompanyName,
                    entity.FromDate,
                    entity.ToDate,
                    entity.RoleId,
                    entity.DesignationId,
                    entity.Salary,
                    entity.FunctionalArea,
                    entity.Location,
                    entity.Others,
                    entity.StatusId,
                    entity.ReasonId,
                    entity.EditedBy,
                    entity.EditedAt
                },
                dto.ReasonToEdit ?? "Previous Employment Updated",
                userId,
                ct
            );

            // 7 Update reasonId
            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            // ------------------- NOTIFICATION SECTION ------------------- //

            // Get created-by user info
            var createdByUser = await _userRepo.GetUserByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("Created by user not found.");

            var companyId = createdByUser.CompanyId;
            var branchId = createdByUser.BranchId;

            // Get HR users for the company
            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    companyId,
                    branchId,
                    ModuleConstants.UserManagement,
                    ModuleConstants.PreviousEmployment,
                    hrUserIds,
                    "Previous Employment Updated",
                    $"{createdByUser.UserName} updated previous employment details and requires HR approval.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    entity.Id.ToString(),
                    ct
                );
            }

            return true;
        }
        public async Task<bool> DeletePreviousEmploymentAsync(int id, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(id, ct)
                         ?? throw new KeyNotFoundException($"Previous employment record {id} not found.");

            var oldSnapshot = entity;

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var reasonId = await _auditRepo.AddAsync(
                nameof(PreviousEmployment),
                entity.Id.ToString(),
                oldSnapshot,
                entity,
                reasonText ?? "Soft deleted previous employment",
                deletedBy,
                ct);

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }
        public async Task UpdatePreviousEmploymentStatus(
     int employmentId,
     int statusId,
     int userId,
     CancellationToken cancellationToken = default)
        {
            if (employmentId <= 0)
                throw new ArgumentException("Invalid employment ID.", nameof(employmentId));

            if (statusId <= 0)
                throw new ArgumentException("Invalid status ID.", nameof(statusId));

            var employment = await _repo.GetByIdAsync(employmentId, cancellationToken)
                ?? throw new KeyNotFoundException("Previous employment record not found.");

            var newStatus = await _repo.GetStatusById(statusId, cancellationToken)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");

            var pendingStatus = await _repo.GetStatusByAction(StatusConstants.Pending, cancellationToken);
            var approvedStatus = await _repo.GetStatusByAction(StatusConstants.Approved, cancellationToken);
            var rejectedStatus = await _repo.GetStatusByAction(StatusConstants.Rejected, cancellationToken);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not configured in the database.");

            // Validate allowed transitions
            if (employment.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // Pending → Approved / Rejected
            }
            else if (employment.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // Rejected → Approved
            }
            else if (employment.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The record is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {employment.StatusId} to {newStatus.StatusId}.");
            }

            // Old value - Audit
            var oldValue = JsonSerializer.Serialize(new
            {
                employment.Id,
                employment.UserId,
                employment.CompanyName,
                employment.FromDate,
                employment.ToDate,
                employment.RoleId,
                employment.DesignationId,
                employment.Salary,
                employment.FunctionalArea,
                employment.Location,
                employment.StatusId,
                employment.CreatedAt,
                employment.EditedAt,
                employment.EditedBy
            });

            // Update
            employment.StatusId = newStatus.StatusId;
            employment.EditedBy = userId;
            employment.EditedAt = DateTime.UtcNow;

            // New value - Audit
            var newValue = JsonSerializer.Serialize(new
            {
                employment.Id,
                employment.UserId,
                employment.CompanyName,
                employment.FromDate,
                employment.ToDate,
                employment.RoleId,
                employment.DesignationId,
                employment.Salary,
                employment.FunctionalArea,
                employment.Location,
                employment.StatusId,
                employment.CreatedAt,
                employment.EditedAt,
                employment.EditedBy
            });

            // Audit log
            await _auditRepo.AddAsync(
                TableConstants.PreviousEmployment,
                employment.Id.ToString(),
                oldValue,
                newValue,
                $"{newStatus.StatusAction} Previous Employment Record",
                userId,
                cancellationToken
            );

            // Update repository
            await _repo.UpdatePreviousEmploymentStatus(
                employmentId, statusId, userId, cancellationToken);

            // ---------------- NOTIFICATION SECTION ---------------- //

            // Get record owner
            var employmentOwner = await _userRepo.GetUserByIdAsync((int)employment.UserId, cancellationToken)
                ?? throw new KeyNotFoundException("Employment owner not found.");

            // HR who updated
            var updatedByUser = await _userRepo.GetUserByIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException("Updating user not found.");

            var companyId = updatedByUser.CompanyId;
            var branchId = updatedByUser.BranchId;

            // Notify employee
            await _notificationService.SendNotificationsAsync(
                companyId,
                branchId,
                ModuleConstants.UserManagement,
                ModuleConstants.PreviousEmploymentApproval,
                new List<int> { employmentOwner.UserId },
                $"Previous Employment {newStatus.StatusAction}",
                $"Your previous employment details have been {newStatus.StatusAction.ToLower()} by {updatedByUser.UserName}.",
                NotificationActions.VIEW_PROFILE,
                employment.Id.ToString(),
                cancellationToken
            );

            AppLogger.Info($"[UpdatePreviousEmploymentStatus] Notification sent to {employmentOwner.UserName} (UserId={employmentOwner.UserId})");
            AppLogger.Info($"[UpdatePreviousEmploymentStatus] EmploymentId={employmentId}, Status={newStatus.StatusAction}, UpdatedBy={userId}");
        }

        public async Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId, cancellationToken);
        }
        public async Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == action, cancellationToken);
        }


    }
}
