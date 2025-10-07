using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class PunchModeService : IPunchModeService
    {
        private readonly IPunchModeRepository _repo;

        public PunchModeService(IPunchModeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<PunchModeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchModeService.ListAsync | IsActive={isActive} Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e =>
                new PunchModeOutDto(e.PunchModeId, e.PunchModeCode, e.PunchModeName, e.IsActive)).ToList();
        }

        public async Task<PunchModeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null :
                new PunchModeOutDto(entity.PunchModeId, entity.PunchModeCode, entity.PunchModeName, entity.IsActive);
        }

        public async Task<PunchModeOutDto> CreateAsync(PunchModeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.PunchModeCode, 30, nameof(dto.PunchModeCode));
            Guard.Name(dto.PunchModeName, 100, nameof(dto.PunchModeName));

            var code = dto.PunchModeCode.Trim().ToUpperInvariant();
            var name = dto.PunchModeName.Trim();

            if (await _repo.ExistsByCodeOrNameAsync(code, name, null, ct))
                throw new InvalidOperationException("Active record with same PunchMode Code or Name already exists.");

            var entity = new PunchModeMaster
            {
                PunchModeCode = code,
                PunchModeName = name,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.CreateAsync(entity, reasonText, createdBy, ct);
            return new PunchModeOutDto(entity.PunchModeId, entity.PunchModeCode, entity.PunchModeName, entity.IsActive);
        }

        public async Task<PunchModeOutDto> UpdateAsync(int id, PunchModeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.PunchModeName, 100, nameof(dto.PunchModeName));

            var name = dto.PunchModeName.Trim();

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchMode not found.");

            if (await _repo.ExistsByCodeOrNameAsync(entity.PunchModeCode, name, id, ct))
                throw new InvalidOperationException("Active record with same PunchMode Name already exists.");

            var old = new PunchModeMaster
            {
                PunchModeId = entity.PunchModeId,
                PunchModeName = entity.PunchModeName,
                IsActive = entity.IsActive
            };

            entity.PunchModeName = name;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            entity = await _repo.UpdateAsync(old, entity, reasonText, editedBy, ct);
            return new PunchModeOutDto(entity.PunchModeId, entity.PunchModeCode, entity.PunchModeName, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchMode not found.");
            var old = new PunchModeMaster { PunchModeId = entity.PunchModeId, IsActive = entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.ActivateAsync(old, entity, reasonText, editedBy, ct);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchMode not found.");
            if (!entity.IsActive) return;

            var old = new PunchModeMaster { PunchModeId = entity.PunchModeId, IsActive = entity.IsActive };

            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(old, entity, reasonText, editedBy, ct);
        }
    }
}
