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
using HRMS_Infrastructure.Repository.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class EmployeeQualificationService : IEmployeeQualificationService
    {
        private readonly IEmployeeQualificationData _repo;
        private readonly HRMSDbContext _context;
        private readonly IAuditRepository _auditRepository;
        private readonly IStatusRepository _statusRepository;
        private readonly IMasterRepo _masterRepo;
        private readonly CurrentUserAccessor _user;
        private readonly INotificationService _notificationService;
        private readonly IUserManagementService _userRepo;
        public EmployeeQualificationService(IEmployeeQualificationData employeeQualificationRepo, HRMSDbContext hRMSDbContext, IAuditRepository auditRepository,IStatusRepository statusRepository, IMasterRepo masterRepo, CurrentUserAccessor currentUserAccessor, INotificationService notificationService, IUserManagementService userManagementService)
        {
            _repo = employeeQualificationRepo;
            _context = hRMSDbContext;
            _auditRepository = auditRepository;
            _statusRepository = statusRepository;
            _masterRepo = masterRepo;
            _user = currentUserAccessor;
            _notificationService = notificationService;
            _userRepo = userManagementService;

        }

        public async Task<PagedResult<EmployeeQualificationDto>> GetEmployeeQualificationsAsync(
     int loggedInUserId,
     int? userId = null,
     int? qualificationId = null,
     bool? isActive = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     Guid? companyId = null,
     short? branchId = null,
     CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Fetching EmployeeQualifications. LoggedInUserId={loggedInUserId}, " +
                            $"UserId={userId}, CompanyId={companyId}, BranchId={branchId}, QualificationId={qualificationId}, " +
                            $"IsActive={isActive}, SearchText={searchText}, PageNo={pageNo}, PageSize={pageSize}");

            // fetch base set from repo (repo should return all matching for company/branch/isActive)
            var (entities, repoTotal) = await _repo.GetAsync(userId, isActive, pageNo, pageSize, companyId, branchId, ct);

            // Apply user-scoped filtering:
            if (userId.HasValue)
            {
                // If caller explicitly asked for a particular user, use that filter
                entities = entities.Where(q => q.UserId == userId.Value).ToList();
            }
            //else
            //{
            //    // No explicit user filter -> return only records for the logged-in user
            //    entities = entities.Where(q => q.UserId == loggedInUserId).ToList();
            //}

            // Qualification filter (if provided)
            if (qualificationId.HasValue)
            {
                entities = entities.Where(q => q.QualificationId == qualificationId.Value).ToList();
            }

            // Text search (if provided)
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lowerSearch = searchText.Trim().ToLower();
                entities = entities.Where(q =>
                    (!string.IsNullOrEmpty(q.Qualification) && q.Qualification.ToLower().Contains(lowerSearch)) ||
                    (!string.IsNullOrEmpty(q.Specialization) && q.Specialization.ToLower().Contains(lowerSearch)) ||
                    (!string.IsNullOrEmpty(q.University) && q.University.ToLower().Contains(lowerSearch)) ||
                    (!string.IsNullOrEmpty(q.Institute) && q.Institute.ToLower().Contains(lowerSearch)) ||
                    (q.CreatedByNavigation?.UserName != null && q.CreatedByNavigation.UserName.ToLower().Contains(lowerSearch)) ||
                    (q.EditedByNavigation?.UserName != null && q.EditedByNavigation.UserName.ToLower().Contains(lowerSearch))
                ).ToList();
            }

            // Compute total after all filtering
            var totalCount = entities.Count();

            // Apply pagination server-side
            if (pageNo <= 0) pageNo = 1;
            if (pageSize <= 0) pageSize = 10;

            var pagedEntities = entities
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var resultItems = pagedEntities.Select(q => new EmployeeQualificationDto
            {
                QualificationId = q.QualificationId,
                UserId = q.UserId,
                Qualification = q.Qualification,
                Specialization = q.Specialization,
                University = q.University,
                Institute = q.Institute,
                MediumOfInstruction = q.MediumOfInstruction,
                YearOfPassing = q.YearOfPassing,
                CourseType = q.CourseType,
                StatusId = q.StatusId,
                StatusName = q.Status?.StatusAction,
                CourseAppraisal = q.CourseAppraisal,
                IsActive = q.IsActive,
                CreatedBy = q.CreatedBy,
                CreatedByName = q.CreatedByNavigation?.UserName,
                EditedBy = q.EditedBy,
                EditedByName = q.EditedByNavigation?.UserName,
                CreatedAt = q.CreatedAt,
                EditedAt = q.EditedAt,
                ReasonId = q.ReasonId

            }).ToList();

            AppLogger.Debug($"[Service] Retrieved {resultItems.Count} employee qualifications (paged). TotalCount={totalCount}");

            return new PagedResult<EmployeeQualificationDto>
            {
                Items = resultItems,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }




        public async Task<bool> CreateEmployeeQualificationAsync(
     EmployeeQualificationInDto dto,
     int loggedInUserId,
     CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var targetUserId = dto.UserId ?? loggedInUserId;

            // Get Pending status
            var status = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == StatusConstants.Pending, ct)
                ?? throw new Exception("Pending status not found.");

            // Create entity
            var entity = new EmployeeQualification
            {
                UserId = targetUserId,
                Qualification = dto.Qualification,
                Specialization = dto.Specialization,
                University = dto.University,
                Institute = dto.Institute,
                MediumOfInstruction = dto.MediumOfInstruction,
                YearOfPassing = dto.YearOfPassing,
                CourseType = dto.CourseType,
                CourseAppraisal = dto.CourseAppraisal,
                StatusId = status.StatusId,
                IsActive = true,
                CreatedBy = loggedInUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(entity, ct);

            // Audit log
            var auditData = new
            {
                entity.QualificationId,
                entity.UserId,
                entity.Qualification,
                entity.Specialization,
                entity.University,
                entity.Institute,
                entity.MediumOfInstruction,
                entity.YearOfPassing,
                entity.CourseType,
                entity.CourseAppraisal,
                entity.StatusId,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt
            };

            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeQualification),
                entity.QualificationId.ToString(),
                oldValue: null,
                newValue: auditData,
                reasonText: "Created new employee qualification",
                loggedInUserId,
                ct
            );

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);
            var createdByUser = await _userRepo.GetUserByIdAsync(loggedInUserId, ct)
                ?? throw new KeyNotFoundException("Creator user not found.");

            var companyId = createdByUser.CompanyId;
            var branchId = createdByUser.BranchId;

            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    companyId,
                    branchId,
                    ModuleConstants.UserManagement,
                    ModuleConstants.EmployeeQualification,
                    hrUserIds,
                    "New Employee Qualification Submitted",
                    $"{createdByUser.UserName} has submitted a new qualification '{entity.Qualification}' for HR review.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    entity.QualificationId.ToString(),
                    ct
                );

                AppLogger.Info($"[CreateEmployeeQualificationAsync] Notification sent to HR users for QualificationId={entity.QualificationId}");
            }
            else
            {
                AppLogger.Warn("[CreateEmployeeQualificationAsync] No HR users found for notification.");
            }

            return true;
        }



        public async Task<bool> UpdateEmployeeQualificationAsync(
      EmployeeQualificationUpdateDto dto,
      int userId,
      CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(dto.QualificationId, ct)
                ?? throw new KeyNotFoundException($"Qualification {dto.QualificationId} not found.");

            // Take old snapshot for audit
            var oldSnapshot = new
            {
                entity.QualificationId,
                entity.Qualification,
                entity.Specialization,
                entity.University,
                entity.Institute,
                entity.MediumOfInstruction,
                entity.YearOfPassing,
                entity.CourseType,
                entity.CourseAppraisal,
                entity.StatusId,
                entity.ReasonId,
                entity.EditedBy,
                entity.EditedAt
            };

            // Update entity fields
            entity.Qualification = dto.Qualification;
            entity.Specialization = dto.Specialization;
            entity.University = dto.University;
            entity.Institute = dto.Institute;
            entity.MediumOfInstruction = dto.MediumOfInstruction;
            entity.YearOfPassing = dto.YearOfPassing;
            entity.CourseType = dto.CourseType;
            entity.CourseAppraisal = dto.CourseAppraisal;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            // Set status to Pending
            var pendingStatus = await _context.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == StatusConstants.Pending, ct)
                ?? throw new Exception("Pending status not found.");
            entity.StatusId = pendingStatus.StatusId;

            // Save updated entity
            await _repo.UpdateAsync(entity, ct);

            // Audit log
            var reasonId = await _auditRepository.AddAsync(
                nameof(EmployeeQualification),
                entity.QualificationId.ToString(),
                oldSnapshot,
                new
                {
                    entity.QualificationId,
                    entity.Qualification,
                    entity.Specialization,
                    entity.University,
                    entity.Institute,
                    entity.MediumOfInstruction,
                    entity.YearOfPassing,
                    entity.CourseType,
                    entity.CourseAppraisal,
                    entity.StatusId,
                    entity.ReasonId,
                    entity.EditedBy,
                    entity.EditedAt
                },
                dto.ReasonToEdit ?? "Employee Qualification Updated",
                userId,
                ct
            );

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            var updatedByUser = await _userRepo.GetUserByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("Updating user not found.");

            var companyId = updatedByUser.CompanyId;
            var branchId = updatedByUser.BranchId;

            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    companyId,
                    branchId,
                    ModuleConstants.UserManagement,
                    ModuleConstants.EmployeeQualification,
                    hrUserIds,
                    "Employee Qualification Updated",
                    $"{updatedByUser.UserName} has updated the qualification '{entity.Qualification}' for HR review.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    entity.QualificationId.ToString(),
                    ct
                );

                AppLogger.Info($"[UpdateEmployeeQualificationAsync] Notification sent to HR users for QualificationId={entity.QualificationId}");
            }
            else
            {
                AppLogger.Warn("[UpdateEmployeeQualificationAsync] No HR users found for notification.");
            }

            return true;
        }


        public async Task<bool> DeleteEmployeeQualificationAsync(int qualificationId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(qualificationId, ct)
                         ?? throw new KeyNotFoundException($"Qualification {qualificationId} not found.");

            var oldSnapshot = entity;

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            

            var reasonId = await _auditRepository.AddAsync(nameof(EmployeeOtherCourse),
                entity.QualificationId.ToString(),
                oldValue: oldSnapshot,
                newValue: entity,
                reasonText: reasonText ?? "Soft deleted employee other course",
                deletedBy,
                ct);

            entity.ReasonId = reasonId;
            await _repo.UpdateAsync(entity, ct);

            return true;
        }
        public async Task UpdateEmployeeQualificationStatus(
         int qualificationId,
         int statusId,
         int userId,
         CancellationToken cancellationToken = default)
        {
            if (qualificationId <= 0)
                throw new ArgumentException("Invalid qualification ID.", nameof(qualificationId));

            if (statusId <= 0)
                throw new ArgumentException("Invalid status ID.", nameof(statusId));

            var qualification = await _repo.GetByIdAsync(qualificationId, cancellationToken)
                ?? throw new KeyNotFoundException("Employee qualification record not found.");

            var newStatus = await _repo.GetStatusById(statusId, cancellationToken)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");

            var pendingStatus = await _repo.GetStatusByAction(StatusConstants.Pending, cancellationToken);
            var approvedStatus = await _repo.GetStatusByAction(StatusConstants.Approved, cancellationToken);
            var rejectedStatus = await _repo.GetStatusByAction(StatusConstants.Rejected, cancellationToken);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");

            // Validate allowed transitions
            if (qualification.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // Pending → Approved / Rejected
            }
            else if (qualification.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                // Rejected → Approved
            }
            else if (qualification.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The record is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {qualification.StatusId} to {newStatus.StatusId}.");
            }

            // Audit old snapshot
            var oldValue = JsonSerializer.Serialize(new
            {
                qualification.QualificationId,
                qualification.UserId,
                qualification.Qualification,
                qualification.Specialization,
                qualification.University,
                qualification.Institute,
                qualification.YearOfPassing,
                qualification.StatusId,
                qualification.CreatedAt,
                qualification.EditedAt,
                qualification.EditedBy
            });

            // Update entity
            qualification.StatusId = newStatus.StatusId;
            qualification.EditedBy = userId;
            qualification.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(new
            {
                qualification.QualificationId,
                qualification.UserId,
                qualification.Qualification,
                qualification.Specialization,
                qualification.University,
                qualification.Institute,
                qualification.YearOfPassing,
                qualification.StatusId,
                qualification.CreatedAt,
                qualification.EditedAt,
                qualification.EditedBy
            });

            // Audit log
            await _auditRepository.AddAsync(
                TableConstants.EmployeeQualification,
                qualification.QualificationId.ToString(),
                oldValue,
                newValue,
                $"{newStatus.StatusAction} Employee Qualification Record",
                userId,
                cancellationToken);

            // Update status in repository
            await _repo.UpdateEmployeeQualificationStatus(
                qualificationId, statusId, userId, cancellationToken);
            var qualificationOwner = await _userRepo.GetUserByIdAsync(qualification.UserId, cancellationToken)
                ?? throw new KeyNotFoundException("Qualification owner not found.");

            // Fetch the HR user who updated
            var updatedByUser = await _userRepo.GetUserByIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException("Updating user not found.");

            var companyId = updatedByUser.CompanyId;
            var branchId = updatedByUser.BranchId;

            // Notify qualification owner about HR action
            await _notificationService.SendNotificationsAsync(
                companyId,
                branchId,
                ModuleConstants.UserManagement,
                ModuleConstants.EmployeeQualificationApproval,
                new List<int> { qualificationOwner.UserId },
                $"Employee Qualification {newStatus.StatusAction}",
                $"Your qualification '{qualification.Qualification}' has been {newStatus.StatusAction.ToLower()} by {updatedByUser.UserName}.",
                NotificationActions.VIEW_PROFILE,
                qualification.QualificationId.ToString(),
                cancellationToken
            );

            AppLogger.Info($"[UpdateEmployeeQualificationStatus] Notification sent to {qualificationOwner.UserName} (UserId={qualificationOwner.UserId})");
            AppLogger.Info($"[UpdateEmployeeQualificationStatus] QualificationId={qualificationId}, Status={newStatus.StatusAction}, UpdatedBy={userId}");
        }



    }
}
