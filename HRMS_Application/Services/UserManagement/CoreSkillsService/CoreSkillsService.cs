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
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(userId, nameof(userId));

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

            var entity = await _repo.GetByIdAsync((int)dto.SkillId, ct)
                         ?? throw new KeyNotFoundException("Core Skill not found.");

            if (entity.UserId != userId)
                throw new UnauthorizedAccessException("You can only update your own skills.");

            var oldValue = entity;

            entity.SkillName = dto.SkillName;
            entity.Notes = dto.Notes;
            entity.LevelOfProficiency = dto.LevelOfProficiency;
            entity.EditedBy = userId;
            entity.UserId = dto.UserId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.CoreSkills,
                entity.SkillId.ToString(),
                oldValue,
                entity,
                "Core Skill Updated",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"CoreSkillsService.UpdateCoreSkill | Id={dto.SkillId} User={userId}");
        }

        public async Task<IEnumerable<CoreSkillsGetDto>> GetCoreSkills(int userId, int? skillId, CancellationToken ct = default)
        {
            var entities = await _repo.GetByUserAsync(userId, skillId, ct);

            return entities.Select(e => new CoreSkillsGetDto
            {
                SkillId = e.SkillId,
                SkillName = e.SkillName,
                Notes = e.Notes,
                LevelOfProficiency = e.LevelOfProficiency,
                CreatedAt = e.CreatedAt,
                EditedAt = e.EditedAt,
                IsActive = e.IsActive,
                StatusId = e.StatusId
            });
        }

        public async Task DeleteCoreSkill(int skillId, int userId, CancellationToken ct = default)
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
                "Core Skill Deleted (Soft Delete)",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Warn($"CoreSkillsService.DeleteCoreSkill | Id={skillId} User={userId}");
        }

        // hr
        public async Task UpdateCoreSkillStatus(int skillId, int statusId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(skillId, nameof(skillId));
            Guard.Positive(statusId, nameof(statusId));

            var entity = await _repo.GetByIdAsync(skillId, ct)
                         ?? throw new KeyNotFoundException("Core Skill not found.");

            var oldValue = entity;

            entity.StatusId = statusId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.CoreSkills,
                entity.SkillId.ToString(),
                oldValue,
                entity,
                $"Core Skill Status Updated to {statusId}",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"CoreSkillsService.UpdateCoreSkillStatus | Id={skillId} Status={statusId} User={userId}");
        }

        // hr       
        public async Task<PagedResult<CoreSkillsGetDto>> GetCoreSkillsByStatus(
    int? statusId,
    int userId,
    int? skillId = null,
    int? targetUserId = null,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var query = _repo.GetByStatusQueryable(statusId, skillId, userId, targetUserId);

            var totalCount = await query.CountAsync(ct);

            List<CoreSkill> skills;
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {                
                skills = await query
                    .OrderBy(c => c.SkillId)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToListAsync(ct);
            }
            else
            {
             
                skills = await query
                    .OrderBy(c => c.SkillId)
                    .ToListAsync(ct);
            }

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
