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

namespace HRMS_Application.Services.UserManagement.CoreSkillsService
{
    public sealed class CoreSkillsService : ICoreSkillsService
    {
        private readonly ICoreSkillsRepository _repo;
        private readonly IAuditRepository _audit;

        public CoreSkillsService(ICoreSkillsRepository repo, IAuditRepository audit)
        {
            _repo = repo;
            _audit = audit;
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

            AppLogger.Info($"CoreSkillsService.AddCoreSkill | User={userId} Skill={dto.SkillName}");
        }

        public async Task UpdateCoreSkill(CoreSkillsDto dto, int userId, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive((int)dto.SkillId, nameof(dto.SkillId));

            if (string.IsNullOrWhiteSpace(dto.SkillName))
                throw new ValidationException("Skill name is required.");

            // Prevent special characters and numbers
            if (!System.Text.RegularExpressions.Regex.IsMatch(dto.SkillName, @"^[A-Za-z\s]+$"))
                throw new ValidationException("Skill name can only contain letters and spaces.");

            var entity = await _repo.GetByIdAsync((int)dto.SkillId, ct)
                         ?? throw new KeyNotFoundException("Core Skill not found.");

           
            bool exists = await _repo.CoreSkillExistsAsync(dto.UserId, dto.SkillName, ct);
            if (exists)
                throw new InvalidOperationException($"The skill '{dto.SkillName}' already exists for this user.");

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

            AppLogger.Info($"CoreSkillsService.UpdateCoreSkill | Id={dto.SkillId} User={userId}");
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

            AppLogger.Info($"CoreSkillsService.UpdateCoreSkillStatus | Id={skillId} → Status={newStatus.StatusId} by User={userId}");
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
