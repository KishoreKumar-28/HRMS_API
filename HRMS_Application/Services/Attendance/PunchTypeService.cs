using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class PunchTypeService : IPunchTypeService
    {
        private readonly IPunchTypeRepository _repo;

        public PunchTypeService(IPunchTypeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<PunchTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchTypeService.ListAsync | IsActive={isActive} Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e =>
                new PunchTypeOutDto(e.PunchTypeId, e.PunchTypeCode, e.PunchTypeName, e.IsEntry, e.IsActive)).ToList();
        }

        public async Task<PunchTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null :
                new PunchTypeOutDto(entity.PunchTypeId, entity.PunchTypeCode, entity.PunchTypeName, entity.IsEntry, entity.IsActive);
        }

        public async Task<PunchTypeOutDto> CreateAsync(PunchTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.PunchTypeCode, 20, nameof(dto.PunchTypeCode));
            Guard.Name(dto.PunchTypeName, 100, nameof(dto.PunchTypeName));

            var code = dto.PunchTypeCode.Trim().ToUpperInvariant();
            var name = dto.PunchTypeName.Trim();

            if (await _repo.ExistsByCodeOrNameAsync(code, name, null, ct))
                throw new InvalidOperationException("Active record with same PunchType Code or Name already exists.");

            var entity = new PunchTypeMaster
            {
                PunchTypeCode = code,
                PunchTypeName = name,
                IsEntry = dto.IsEntry,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.CreateAsync(entity, reasonText, createdBy, ct);

            return new PunchTypeOutDto(entity.PunchTypeId, entity.PunchTypeCode, entity.PunchTypeName, entity.IsEntry, entity.IsActive);
        }

        public async Task<PunchTypeOutDto> UpdateAsync(int id, PunchTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.PunchTypeName, 100, nameof(dto.PunchTypeName));

            var name = dto.PunchTypeName.Trim();

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchType not found.");

            if (await _repo.ExistsByCodeOrNameAsync(entity.PunchTypeCode, name, id, ct))
                throw new InvalidOperationException("Active record with same PunchType Name already exists.");

            var old = new PunchTypeMaster
            {
                PunchTypeId = entity.PunchTypeId,
                PunchTypeName = entity.PunchTypeName,
                IsEntry = entity.IsEntry,
                IsActive = entity.IsActive
            };

            entity.PunchTypeName = name;
            entity.IsEntry = dto.IsEntry;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            entity = await _repo.UpdateAsync(old, entity, reasonText, editedBy, ct);
            return new PunchTypeOutDto(entity.PunchTypeId, entity.PunchTypeCode, entity.PunchTypeName, entity.IsEntry, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchType not found.");
            var old = new PunchTypeMaster { PunchTypeId = entity.PunchTypeId, IsActive = entity.IsActive };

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

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchType not found.");
            if (!entity.IsActive) return;

            var old = new PunchTypeMaster { PunchTypeId = entity.PunchTypeId, IsActive = entity.IsActive };

            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(old, entity, reasonText, editedBy, ct);
        }
    }
}
