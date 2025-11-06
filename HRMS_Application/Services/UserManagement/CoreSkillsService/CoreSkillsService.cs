using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.CoreSkills;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using System.Text.Json;
using HRMS_Infrastructure.Interfaces.UserManagement.CoreSkillsRepository;
using HRMS_Application.Interfaces.UserManagement.CoreSkillsService;
using Microsoft.EntityFrameworkCore;
using HRMS_Domain.Utilities.Pagination;
using System.ComponentModel.DataAnnotations;
using HRMS_Domain.Utilities.JWT;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;

namespace HRMS_Application.Services.UserManagement.CoreSkillsService
{
    public sealed class CoreSkillsService : ICoreSkillsService
    {
        private readonly ICoreSkillsRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _user;
        private readonly INotificationService _notificationService;
        private readonly IUserManagementService _userRepo;

        public CoreSkillsService(ICoreSkillsRepository repo, IAuditRepository audit, CurrentUserAccessor currentUserAccessor, INotificationService notificationService, IUserManagementService userManagementService)
        {
            _repo = repo;
            _audit = audit;
            _user = currentUserAccessor;
            _notificationService = notificationService;
            _userRepo = userManagementService;
        }

        public async Task AddCoreSkill(CoreSkillsDto dto, int userId, CancellationToken ct = default)
        {

            if (string.IsNullOrWhiteSpace(dto.SkillName))
                throw new ValidationException("Skill name is required.");

            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.SkillName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Skill name can only contain letters and spaces.");

            bool exists = await _repo.CoreSkillExistsAsync(dto.UserId, dto.SkillName, ct);
            if (exists)
                throw new InvalidOperationException($"The skill '{dto.SkillName}' already exists for this user.");


            // Fetch Pending status dynamically
            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct)
                                ?? throw new InvalidOperationException("Pending status not configured in the database.");

            var entity = new CoreSkill
            {
                SkillName = dto.SkillName,
                Notes = dto.Notes,
                LevelOfProficiency = dto.LevelOfProficiency,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                UserId = dto.UserId,
                IsActive = true,
                StatusId = pendingStatus.StatusId
            };

            await _repo.AddAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.CoreSkills,
                entity.SkillId.ToString(),
                null,
                entity,
                "New Core Skill Added",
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
                ModuleConstants.CoreSkill,
                ct
                );

            string notifTitle = config?.Title ?? "New Core Skill Submitted";
            string notifMessage = config?.Description
                ?? $"{createdByUser.UserName} has submitted a new core skill '{dto.SkillName}' for HR approval.";
            string notifAction = config?.Action ?? NotificationActions.WORKFORCE_PENDING_APPROVALS;

            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    hrUserIds,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.SkillId.ToString(),
                    ct
                );

                AppLogger.Info($"[AddCoreSkill] Notification sent to HR users for skill '{dto.SkillName}'.");
            }
            else
            {
                AppLogger.Warn("[AddCoreSkill] No HR users found for notification.");
            }

            AppLogger.Info($"[AddCoreSkill] Core skill added successfully. SkillId={entity.SkillId}");
        }

        public async Task UpdateCoreSkill(CoreSkillsDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive((int)dto.SkillId, nameof(dto.SkillId));

            if (string.IsNullOrWhiteSpace(dto.SkillName))
                throw new ValidationException("Skill name is required.");
           
            var entity = await _repo.GetByIdAsync((int)dto.SkillId, ct)
                         ?? throw new KeyNotFoundException("Core Skill not found.");
        
            var oldValue = entity;

            entity.SkillName = dto.SkillName;
            entity.Notes = dto.Notes;
            entity.LevelOfProficiency = dto.LevelOfProficiency;
            entity.EditedBy = userId;
            entity.UserId = dto.UserId;            
            entity.EditedAt = DateTime.UtcNow;

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct)
                        ?? throw new InvalidOperationException("Pending status not configured in the database.");

            entity.StatusId = pendingStatus.StatusId;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.CoreSkills,
                entity.SkillId.ToString(),
                oldValue,
                entity,
                dto.ReasonToEdit ?? "Core Skill Updated",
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
                ModuleConstants.CoreSkill,
                ct
            );

            string notifTitle = config?.Title ?? "Core Skill Updated";
            string notifMessage = config?.Description
                ?? $"{updatedByUser.UserName} has updated the core skill '{dto.SkillName}' for HR approval.";
            string notifAction = config?.Action ?? NotificationActions.WORKFORCE_PENDING_APPROVALS;

            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, ct);
            
            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    hrUserIds,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    entity.SkillId.ToString(),
                    ct
                );

                AppLogger.Info($"[UpdateCoreSkill] Notification sent to HR users for updated skill '{dto.SkillName}'.");
            }
            else
            {
                AppLogger.Warn("[UpdateCoreSkill] No HR users found for notification.");
            }

            AppLogger.Info($"[UpdateCoreSkill] Core skill updated successfully. SkillId={entity.SkillId}");

        }

        public async Task DeleteCoreSkill(int skillId, int userId, string reasonText, CancellationToken ct = default)
        {
            var entity = await _repo.GetByIdAsync(skillId, ct)
                         ?? throw new KeyNotFoundException("Core Skill not found.");

            if (entity.UserId != userId)
                throw new UnauthorizedAccessException("You can only delete your own skill.");

            var oldValue = entity;

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.CoreSkills,
                entity.SkillId.ToString(),
                oldValue,
                entity,
                string.IsNullOrWhiteSpace(reasonText) ? "Core Skill Deleted (Soft Delete)" : reasonText,
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Warn($"CoreSkillsService.DeleteCoreSkill | Id={skillId} User={userId}");
        }

        // hr
        public async Task UpdateCoreSkillStatus(int skillId, int statusId, int userId, CancellationToken ct = default)
        {
            if (skillId <= 0)
                throw new ArgumentException("Invalid skill ID.", nameof(skillId));

            if (statusId <= 0)
                throw new ArgumentException("Invalid status ID.", nameof(statusId));

            var skill = await _repo.GetByIdAsync(skillId, ct)
                        ?? throw new KeyNotFoundException("Core Skill not found.");

            var newStatus = await _repo.GetStatusById(statusId, ct)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");

            var pendingStatus = await _repo.GetStatusByActionAsync("Pending", ct);
            var approvedStatus = await _repo.GetStatusByActionAsync("Approved", ct);
            var rejectedStatus = await _repo.GetStatusByActionAsync("Rejected", ct);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
            {
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");
            }
            
            if (skill.StatusId == pendingStatus.StatusId &&
                (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                // Pending → Approved / Rejected (valid)
            }
            else if (skill.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The skill is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {skill.StatusId} to {newStatus.StatusId}.");
            }

            var oldValue = JsonSerializer.Serialize(skill);

            skill.StatusId = newStatus.StatusId;
            skill.EditedBy = userId;
            skill.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(skill);

            var auditId = await _audit.AddAsync(
                TableConstants.CoreSkills,
                skill.SkillId.ToString(),
                oldValue,
                newValue,
                $"{newStatus.StatusAction} Core Skill",
                userId,
                ct);

            skill.ReasonId = auditId;

            await _repo.UpdateAsync(skill, ct);

            var skillOwner = await _userRepo.GetUserByIdAsync(skill.UserId, ct)
                ?? throw new KeyNotFoundException("Skill owner not found.");

            var updatedBy = await _userRepo.GetUserByIdAsync(userId, ct)
                ?? throw new KeyNotFoundException("Updated user not found.");

            var companyId = updatedBy.CompanyId;
            
            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.CoreSkillHrApprove, 
                ct
            );

            string notifTitle = config?.Title ?? $"Core Skill {newStatus.StatusAction}";
            string notifMessage = config?.Description
                ?? $"Your core skill '{skill.SkillName}' has been {newStatus.StatusAction.ToLower()} by {updatedBy.UserName}.";
            string notifAction = config?.Action ?? NotificationActions.MY_PROFILE_VIEW;
            
            await _notificationService.SendNotificationAsync(
                skillOwner.UserId,
                notifTitle,
                notifMessage,
                notifAction,
                skill.SkillId.ToString(),
                ct
            );

            AppLogger.Info($"[UpdateCoreSkillStatus] Notification sent to {skillOwner.UserName} (UserId={skillOwner.UserId})");
        }


        // hr       
        public async Task<PagedResult<CoreSkillsGetDto>> GetCoreSkillsAsync(
        int userId,
        int? skillId = null,
        int? targetUserId = null,
        string? searchText = null,
        int? pageNo = 1,
        int? pageSize = 10,
        Guid? companyId = null,
        short? branchId = null,
        CancellationToken ct = default)
        {
            var (skills, totalCount) = await _repo.GetCoreSkillsAsync(
                userId, skillId, targetUserId, searchText, pageNo, pageSize, companyId, branchId, ct);

            var result = skills.Select(s => new CoreSkillsGetDto
            {
                SkillId = s.SkillId,    
                SkillName = s.SkillName,
                Notes = s.Notes,
                LevelOfProficiency = s.LevelOfProficiency,
                CreatedAt = s.CreatedAt,
                EditedAt = s.EditedAt,
                IsActive = s.IsActive,
                StatusId = s.StatusId,
                StatusName = s.Status?.StatusAction,
                CreatedByName = s.CreatedByNavigation?.UserName,
                EditedByName = s.EditedByNavigation?.UserName,
                UserName = s.User?.UserName
            });

            return new PagedResult<CoreSkillsGetDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }


    }
}
