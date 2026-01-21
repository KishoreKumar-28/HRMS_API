using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.EmployeeAchievementService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement.EmploymentAchievementRepository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement.EmployeeAchievementService
{
    public class EmployeeAchievementService : IEmployeeAchievementService
    {
        private readonly IEmployeeAchievementRepository _repository;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _user;
        private readonly INotificationService _notificationService;
        private readonly IUserManagementService _userRepo;


        public EmployeeAchievementService(IEmployeeAchievementRepository repository, IAuditRepository audit, CurrentUserAccessor currentUserAccessor, INotificationService notificationService, IUserManagementService userManagementService)
        {
            _repository = repository;
            _audit = audit;
            _user = currentUserAccessor;
            _notificationService = notificationService;
            _userRepo = userManagementService;
        }

        public async Task AddEmployeeAchievement(EmployeeAchievementDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (!dto.AchievementApplicable)
            {
                await _repository.SoftDeleteUserCourses(dto.UserId, cancellationToken);
                var placeholderAchievement = new EmployeeAchievement
                {
                    AchievementApplicable = false,
                    Achievement = null,
                    AchievementTypeId = null,
                    Notes = null,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    UserId = dto.UserId,
                    IsActive = true
                };

                var newValue = JsonSerializer.Serialize(new
                {
                    placeholderAchievement.AchievementId,
                    placeholderAchievement.StatusId,
                    placeholderAchievement.EditedBy,
                    placeholderAchievement.EditedAt
                });
                var auditId = await _audit.AddAsync(
                    TableConstants.EmployeeAchievement,
                    placeholderAchievement.AchievementId.ToString(),
                    null,
                    newValue,
                    "Employee achievement marked as not applicable",
                    userId);

                await _repository.AddEmployeeAchievement(placeholderAchievement, userId, cancellationToken);
                return;
            }

            if (string.IsNullOrWhiteSpace(dto.Achievement))
                throw new ValidationException("Achievement name is required.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Achievement, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Achievement name can only contain letters and spaces.");

            bool exists = await _repository.EmployeeAchievementExistsAsync(dto.UserId, dto.Achievement, cancellationToken);
            if (exists)
                throw new InvalidOperationException($"The achievement '{dto.Achievement}' already exists for this user.");

            var employeeAchievement = new EmployeeAchievement
            {
                AchievementApplicable = dto.AchievementApplicable,
                Achievement = dto.Achievement,
                AchievementTypeId = dto.AchievementTypeId,
                Notes = dto.Notes,                
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                UserId = dto.UserId,               
                IsActive = true
            };


            var newValueJson = JsonSerializer.Serialize(new
            {
                employeeAchievement.AchievementId,
                employeeAchievement.StatusId,
                employeeAchievement.EditedBy,
                employeeAchievement.EditedAt
            });

            var auditLog = await _audit.AddAsync(TableConstants.EmployeeAchievement, employeeAchievement.AchievementId.ToString(), null, newValueJson, "New EmployeeAchievement Added", userId);

            await _repository.AddEmployeeAchievement(employeeAchievement, userId, cancellationToken);

            var createdByUser = await _userRepo.GetUserByIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException("Created by user not found.");

            var companyId = createdByUser.CompanyId;
            var branchId = createdByUser.BranchId;

            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, cancellationToken);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    companyId,
                    branchId,
                    ModuleConstants.UserManagement,
                    ModuleConstants.EmployeeAchievement,
                    hrUserIds,
                    "New Employee Achievement Submitted",
                    $"{createdByUser.UserName} has submitted a new achievement '{dto.Achievement}' for HR review.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    employeeAchievement.AchievementId.ToString(),
                    cancellationToken
                );

                AppLogger.Info($"[AddEmployeeAchievement] Notification sent to HR users for achievement '{dto.Achievement}'.");
            }
            else
            {
                AppLogger.Warn("[AddEmployeeAchievement] No HR users found for notification.");
            }

            AppLogger.Info($"[AddEmployeeAchievement] Employee achievement added successfully. AchievementId={employeeAchievement.AchievementId}");

        }

        public async Task UpdateEmployeeAchievement(EmployeeAchievementDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (!dto.AchievementApplicable)
            {
                await _repository.SoftDeleteUserCourses(dto.UserId, cancellationToken);
                var placeholderAchievement = new EmployeeAchievement
                {
                    AchievementApplicable = false,
                    Achievement = null,
                    AchievementTypeId = null,
                    Notes = null,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    UserId = dto.UserId,
                    IsActive = true
                };

                var newValue = new
                {
                    placeholderAchievement.AchievementApplicable,
                    placeholderAchievement.UserId,
                    placeholderAchievement.CreatedBy
                };

                var auditId = await _audit.AddAsync(
                    TableConstants.EmployeeAchievement,
                    placeholderAchievement.AchievementId.ToString(),
                    null,
                    newValue,
                    "Employee achievement marked as not applicable",
                    userId);

                placeholderAchievement.ReasonId = auditId;

                await _repository.AddEmployeeAchievement(placeholderAchievement, userId, cancellationToken);
                return;
            }

            if (string.IsNullOrWhiteSpace(dto.Achievement))
                throw new ValidationException("Achievement name is required.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.Achievement, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Achievement name can only contain letters and spaces.");


            var existingAchievement = await _repository.GetEmployeeAchievementById(dto.AchievementId!.Value, cancellationToken);
            if (existingAchievement == null)
                throw new Exception("Existing Achievement not found");


            var oldValueJson = new
            {
                existingAchievement.Achievement,
                existingAchievement.AchievementTypeId,
                existingAchievement.Notes,
                existingAchievement.AchievementApplicable,
                existingAchievement.UserId
            };


            existingAchievement.AchievementApplicable = dto.AchievementApplicable;

            if (!string.IsNullOrWhiteSpace(dto.Achievement))
                existingAchievement.Achievement = dto.Achievement;
            if (dto.AchievementTypeId.HasValue)
                existingAchievement.AchievementTypeId = dto.AchievementTypeId.Value;
            if (!string.IsNullOrWhiteSpace(dto.Notes))
                existingAchievement.Notes = dto.Notes;

            existingAchievement.EditedBy = userId;
            existingAchievement.UserId = dto.UserId;
            existingAchievement.EditedAt = DateTime.UtcNow;

            var newValueJson = new
            {
                existingAchievement.Achievement,
                existingAchievement.AchievementTypeId,
                existingAchievement.Notes,
                existingAchievement.AchievementApplicable,
                existingAchievement.UserId,
                existingAchievement.EditedBy,
                existingAchievement.EditedAt
            };

            var auditLog = await _audit.AddAsync(TableConstants.EmployeeAchievement, existingAchievement.AchievementId.ToString(), oldValueJson, newValueJson, dto.ReasonToEdit ?? "Employee Achievement Updated", userId);
            existingAchievement.ReasonId = auditLog;

            await _repository.UpdateEmployeeAchievement(existingAchievement, userId, cancellationToken);

            var editedByUser = await _userRepo.GetUserByIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException("Edited by user not found.");

            var companyId = editedByUser.CompanyId;

            var branchId = editedByUser.BranchId;

            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, cancellationToken);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    companyId,
                    branchId,
                    ModuleConstants.UserManagement,
                    ModuleConstants.EmployeeAchievement,
                    hrUserIds,
                    "Employee Achievement Updated",
                    $"{editedByUser.UserName} has updated the achievement '{dto.Achievement}' for HR review.",
                    NotificationActions.WORKFORCE_PENDING_APPROVALS,
                    existingAchievement.AchievementId.ToString(),
                    cancellationToken
                );

                AppLogger.Info($"[UpdateEmployeeAchievement] Notification sent to HR users for updated achievement '{dto.Achievement}'.");
            }
            else
            {
                AppLogger.Warn("[UpdateEmployeeAchievement] No HR users found for notification.");
            }

            AppLogger.Info($"[UpdateEmployeeAchievement] Employee achievement updated successfully. AchievementId={existingAchievement.AchievementId}");
        }

        public async Task DeleteEmployeeAchievement(int achievementId, int userId, string reasonText, CancellationToken cancellationToken = default)
        {
            if(achievementId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(achievementId), "AchievementId must be greater than zero");
            }

            var existingAchievement = await _repository.GetEmployeeAchievementById(achievementId, cancellationToken);
            if (existingAchievement == null)
                throw new Exception("Existing Achievement not found");

            var oldValueJson = JsonSerializer.Serialize(new
            {
                existingAchievement.AchievementId,
                existingAchievement.Achievement,
                existingAchievement.AchievementTypeId,
                existingAchievement.Notes,
                existingAchievement.AchievementApplicable,
                existingAchievement.UserId,
                existingAchievement.IsActive
            });

            existingAchievement.IsActive = false;
            existingAchievement.EditedBy = userId;
            existingAchievement.EditedAt = DateTime.UtcNow;
            
            var newValueJson = JsonSerializer.Serialize(new
            {
                existingAchievement.AchievementId,
                existingAchievement.IsActive,
                existingAchievement.EditedBy,
                existingAchievement.EditedAt
            });

            var auditLog = await _audit.AddAsync(TableConstants.EmployeeAchievement, existingAchievement.AchievementId.ToString(), oldValueJson, newValueJson, string.IsNullOrWhiteSpace(reasonText) ? "Employee Achievement Deleted" : reasonText, userId);

            await _repository.DeleteEmployeeAchievement(existingAchievement, userId, cancellationToken);
        }

        // HR use
        public async Task UpdateEmployeeAchievement(int achievementId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if (achievementId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(achievementId), "AchievementId must be greater than zero");
            }
            if (statusId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(statusId), "StatusId must be greater than zero");
            }

            var achievement = await _repository.GetEmployeeAchievementById(achievementId);

            if (achievement == null)
                throw new KeyNotFoundException("achievement not found.");

            var newStatus = await _repository.GetStatusById(statusId, cancellationToken)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");


            var pendingStatus = await _repository.GetStatusByAction(StatusConstants.Pending, cancellationToken);
            var approvedStatus = await _repository.GetStatusByAction(StatusConstants.Approved, cancellationToken);
            var rejectedStatus = await _repository.GetStatusByAction(StatusConstants.Rejected, cancellationToken);


            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
            {
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");
            }

            if (achievement.StatusId == pendingStatus.StatusId &&
               (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {

            }
            else if (achievement.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {

            }
            else if (achievement.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The course is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {achievement.StatusId} to {newStatus.StatusId}.");
            }

            var oldValue = JsonSerializer.Serialize(new
            {
                achievement.AchievementId,
                achievement.Achievement,
                achievement.StatusId,
                achievement.UserId,
                achievement.IsActive
            });

            achievement.StatusId = newStatus.StatusId;
            achievement.EditedBy = userId;
            achievement.EditedAt = DateTime.UtcNow;

            var newValueJson = JsonSerializer.Serialize(new
            {
                achievement.AchievementId,
                achievement.StatusId,
                achievement.EditedBy,
                achievement.EditedAt
            });

            var auditLog = await _audit.AddAsync(TableConstants.CertificationCourse, achievement.AchievementId.ToString(), oldValue, newValueJson, $"{newStatus.StatusAction} Employee Achievement", userId);

            await _repository.UpdateEmployeeAchievement(achievementId, statusId, userId, cancellationToken);

            var achievementOwner = await _userRepo.GetUserByIdAsync(achievement.UserId, cancellationToken)
                ?? throw new KeyNotFoundException("Achievement owner not found.");

            var updatedBy = await _userRepo.GetUserByIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException("Updated user not found.");

            var companyId = updatedBy.CompanyId;
            var branchId = updatedBy.BranchId;

            await _notificationService.SendNotificationsAsync(
                companyId,
                branchId,
                ModuleConstants.UserManagement,
                ModuleConstants.EmployeeAchievementHrApprove,
                new List<int> { achievementOwner.UserId },
                $"Employee Achievement {newStatus.StatusAction}",
                $"Your achievement '{achievement.Achievement}' has been {newStatus.StatusAction.ToLower()} by {updatedBy.UserName}.",
                NotificationActions.VIEW_PROFILE,
                achievement.AchievementId.ToString(),
                cancellationToken
            );

            AppLogger.Info($"[UpdateEmployeeAchievementStatus] Notification sent to {achievementOwner.UserName} (UserId={achievementOwner.UserId}).");

        }

        // HR use     
        public async Task<PagedResult<EmployeeArchievementGetDto>> GetEmployeeAchievementsAsync(
            int userId,
            int? achievementId = null,
            int? targetUserId = null,
            string? searchText = null,
            int? pageNo = 1,
            int? pageSize = 10,
            Guid? companyId = null,
            short? branchId = null,
            CancellationToken cancellationToken = default)
        {
            var (achievements, totalCount) = await _repository.GetEmployeeAchievementsAsync(
                userId, achievementId, targetUserId, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);

            var filteredCourses = achievements
                .Where(a => a.AchievementApplicable == true && !string.IsNullOrWhiteSpace(a.Achievement))
                .ToList();

            var result = filteredCourses.Select(a => new EmployeeArchievementGetDto
            {
                AchievementId = a.AchievementId,
                AchievementApplicable = a.AchievementApplicable,
                Achievement = a.Achievement,
                AchievementTypeId = (int)a.AchievementTypeId,
                AchievementTypeName = a.AchievementType?.TypeName,
                Notes = a.Notes,
                CreatedAt = a.CreatedAt,
                EditedAt = a.EditedAt,                
                IsActive = a.IsActive,
                StatusId = a.StatusId,
                StatusName = a.Status?.StatusAction,
                CreatedByName = a.CreatedByNavigation?.UserName,
                EditedByName = a.EditedByNavigation?.UserName,
                UserName = a.User?.UserName
            });

            return new PagedResult<EmployeeArchievementGetDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }



    }
}
