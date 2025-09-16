using HRMS_Application.Interfaces.CoreSkillsService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.CoreSkills;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.CoreSkillsRepository;
using HRMS_Infrastructure.Interfaces.Audit;
using System.Text.Json;

namespace HRMS_Application.Services.CoreSkillsService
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
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = false,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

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
                UserId = userId,
                IsActive = true,
                StatusId = pendingStatus.StatusId
            };

            await _repo.AddAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.CoreSkills,
                entity.SkillId.ToString(),
                null,
                JsonSerializer.Serialize(entity,_jsonOptions),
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

            var oldValue = JsonSerializer.Serialize(entity, _jsonOptions);

            entity.SkillName = dto.SkillName;
            entity.Notes = dto.Notes;
            entity.LevelOfProficiency = dto.LevelOfProficiency;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.CoreSkills,
                entity.SkillId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, _jsonOptions),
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

            var oldValue = JsonSerializer.Serialize(entity, _jsonOptions);

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.CoreSkills,
                entity.SkillId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, _jsonOptions),
                "Core Skill Deleted (Soft Delete)",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Warn($"CoreSkillsService.DeleteCoreSkill | Id={skillId} User={userId}");
        }

        public async Task UpdateCoreSkillStatus(int skillId, int statusId, int userId, CancellationToken ct = default)
        {
            Guard.Positive(skillId, nameof(skillId));
            Guard.Positive(statusId, nameof(statusId));

            var entity = await _repo.GetByIdAsync(skillId, ct)
                         ?? throw new KeyNotFoundException("Core Skill not found.");

            var oldValue = JsonSerializer.Serialize(entity, _jsonOptions);

            entity.StatusId = statusId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(entity, ct);

            var auditId = await _audit.AddAsync(
                TableConstants.CoreSkills,
                entity.SkillId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity, _jsonOptions),
                $"Core Skill Status Updated to {statusId}",
                userId,
                ct);

            entity.ReasonId = auditId;
            await _repo.UpdateAsync(entity, ct);

            AppLogger.Info($"CoreSkillsService.UpdateCoreSkillStatus | Id={skillId} Status={statusId} User={userId}");
        }

        public Task<IEnumerable<CoreSkill>> GetCoreSkillByStatus(int? skillId, int statusId, int userId, CancellationToken ct = default)
        {
            return _repo.GetByStatusAsync(statusId, skillId, ct);
        }
    }
}
