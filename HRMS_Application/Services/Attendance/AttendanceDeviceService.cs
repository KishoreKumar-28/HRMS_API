using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceDeviceService : IAttendanceDeviceService
    {
        private readonly IAttendanceDeviceRepository _repo;

        public AttendanceDeviceService(IAttendanceDeviceRepository repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<AttendanceDeviceOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendanceDeviceService.ListAsync | IsActive={isActive}, Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e =>
                new AttendanceDeviceOutDto(e.DeviceId, e.DeviceName, e.DeviceTypeId, e.IsActive)).ToList();
        }

        public async Task<AttendanceDeviceOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var entity = await _repo.GetAsync(id, ct);
            return entity is null
                ? null
                : new AttendanceDeviceOutDto(entity.DeviceId, entity.DeviceName, entity.DeviceTypeId, entity.IsActive);
        }

        public async Task<AttendanceDeviceOutDto> CreateAsync(AttendanceDeviceCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.DeviceName, 100, nameof(dto.DeviceName));
            Guard.Positive(dto.DeviceTypeId, nameof(dto.DeviceTypeId));

            var deviceName = dto.DeviceName.Trim();

            if (await _repo.ExistsByNameAsync(deviceName, null, ct))
                throw new InvalidOperationException("Active record with same Device Name already exists.");

            var entity = new AttendanceDevice
            {
                DeviceName = deviceName,
                DeviceTypeId = dto.DeviceTypeId,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.CreateAsync(entity, reasonText, createdBy, ct);
            return new AttendanceDeviceOutDto(entity.DeviceId, entity.DeviceName, entity.DeviceTypeId, entity.IsActive);
        }

        public async Task<AttendanceDeviceOutDto> UpdateAsync(int id, AttendanceDeviceUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.DeviceName, 100, nameof(dto.DeviceName));
            Guard.Positive(dto.DeviceTypeId, nameof(dto.DeviceTypeId));

            var deviceName = dto.DeviceName.Trim();

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Device not found.");

            if (await _repo.ExistsByNameAsync(deviceName, id, ct))
                throw new InvalidOperationException("Active record with same Device Name already exists.");

            var old = new AttendanceDevice
            {
                DeviceId = entity.DeviceId,
                DeviceName = entity.DeviceName,
                DeviceTypeId = entity.DeviceTypeId,
                IsActive = entity.IsActive
            };

            entity.DeviceName = deviceName;
            entity.DeviceTypeId = dto.DeviceTypeId;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            entity = await _repo.UpdateAsync(old, entity, reasonText, editedBy, ct);
            return new AttendanceDeviceOutDto(entity.DeviceId, entity.DeviceName, entity.DeviceTypeId, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Device not found.");
            var old = new AttendanceDevice { DeviceId = entity.DeviceId, IsActive = entity.IsActive };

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

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Device not found.");
            if (!entity.IsActive) return;

            var old = new AttendanceDevice { DeviceId = entity.DeviceId, IsActive = entity.IsActive };

            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(old, entity, reasonText, editedBy, ct);
        }
    }
}
