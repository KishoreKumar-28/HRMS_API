using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class DeviceTypeService : IDeviceTypeService
    {
        private readonly IDeviceTypeRepository _repo;

        public DeviceTypeService(IDeviceTypeRepository repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<DeviceTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"DeviceTypeService.ListAsync | IsActive={isActive} Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e =>
                new DeviceTypeOutDto(e.DeviceTypeId, e.DeviceTypeCode, e.DeviceTypeName, e.IsActive)).ToList();
        }

        public async Task<DeviceTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null :
                new DeviceTypeOutDto(entity.DeviceTypeId, entity.DeviceTypeCode, entity.DeviceTypeName, entity.IsActive);
        }

        public async Task<DeviceTypeOutDto> CreateAsync(DeviceTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.DeviceTypeCode, 30, nameof(dto.DeviceTypeCode));
            Guard.Name(dto.DeviceTypeName, 100, nameof(dto.DeviceTypeName));

            var code = dto.DeviceTypeCode.Trim().ToUpperInvariant();
            var name = dto.DeviceTypeName.Trim();

            if (await _repo.ExistsByCodeOrNameAsync(code, name, null, ct))
                throw new InvalidOperationException("Active record with same DeviceType Code or Name already exists.");

            var entity = new DeviceTypeMaster
            {
                DeviceTypeCode = code,
                DeviceTypeName = name,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.CreateAsync(entity, reasonText, createdBy, ct);
            return new DeviceTypeOutDto(entity.DeviceTypeId, entity.DeviceTypeCode, entity.DeviceTypeName, entity.IsActive);
        }

        public async Task<DeviceTypeOutDto> UpdateAsync(int id, DeviceTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.DeviceTypeName, 100, nameof(dto.DeviceTypeName));

            var name = dto.DeviceTypeName.Trim();

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("DeviceType not found.");

            if (await _repo.ExistsByCodeOrNameAsync(entity.DeviceTypeCode, name, id, ct))
                throw new InvalidOperationException("Active record with same DeviceType Name already exists.");

            var old = new DeviceTypeMaster
            {
                DeviceTypeId = entity.DeviceTypeId,
                DeviceTypeName = entity.DeviceTypeName,
                IsActive = entity.IsActive
            };

            entity.DeviceTypeName = name;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            entity = await _repo.UpdateAsync(old, entity, reasonText, editedBy, ct);
            return new DeviceTypeOutDto(entity.DeviceTypeId, entity.DeviceTypeCode, entity.DeviceTypeName, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("DeviceType not found.");
            var old = new DeviceTypeMaster { DeviceTypeId = entity.DeviceTypeId, IsActive = entity.IsActive };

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

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("DeviceType not found.");
            if (!entity.IsActive) return;

            var old = new DeviceTypeMaster { DeviceTypeId = entity.DeviceTypeId, IsActive = entity.IsActive };

            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(old, entity, reasonText, editedBy, ct);
        }
    }
}
