using System.Text.RegularExpressions;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceDeviceService : IAttendanceDeviceService
    {
        private readonly IAttendanceDeviceRepository _repo;
        public AttendanceDeviceService(IAttendanceDeviceRepository repo) => _repo = repo;

        private static string GenerateCode(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required for code generation.", nameof(name));
            var clean = Regex.Replace(name.Trim(), @"\s+", "_");
            return clean.ToUpperInvariant();
        }

        public async Task<PagedResult<AttendanceDeviceOutDto>> ListAsync(
            bool? isActive,
            string? q,
            int page = 1,
            int pageSize = 12,
            CancellationToken ct = default)
        {
            Guard.Positive(page, nameof(page));
            Guard.Positive(pageSize, nameof(pageSize));

            var (entities, totalCount) = await _repo.ListAsync(isActive, q, page, pageSize, ct);
            var items = entities
                .Select(e => new AttendanceDeviceOutDto(e.DeviceId, e.DeviceName, e.DeviceTypeId, e.IsActive))
                .ToList();

            return new PagedResult<AttendanceDeviceOutDto>(page, pageSize, totalCount, items);
        }
        public async Task<AttendanceDeviceOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var e = await _repo.GetAsync(id, ct);
            return e is null ? null : new AttendanceDeviceOutDto(e.DeviceId, e.DeviceName, e.DeviceTypeId, e.IsActive);
        }

        public async Task<AttendanceDeviceOutDto> CreateAsync(AttendanceDeviceCreateDto dto, int createdBy, string reason, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Name(dto.DeviceName);
            Guard.Positive(dto.DeviceTypeId, nameof(dto.DeviceTypeId));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reason);

            var name = dto.DeviceName.Trim();
            var exists = await _repo.ExistsByNameAsync(name, dto.DeviceTypeId, null, ct);
            Guard.EnsureUnique(exists, "Active record with same Device already exists under this Device Type.");

            var entity = new AttendanceDevice
            {
                DeviceName = name,
                DeviceTypeId = dto.DeviceTypeId,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            entity = await _repo.CreateAsync(entity, reason, createdBy, ct);
            return new AttendanceDeviceOutDto(entity.DeviceId, entity.DeviceName, entity.DeviceTypeId, entity.IsActive);
        }

        public async Task<AttendanceDeviceOutDto> UpdateAsync(int id, AttendanceDeviceUpdateDto dto, int editedBy, string reason, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Name(dto.DeviceName);
            Guard.Positive(dto.DeviceTypeId, nameof(dto.DeviceTypeId));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reason);

            var existing = await _repo.GetAsync(id, ct)
                ?? throw new InvalidOperationException("Record not found.");

            var oldSnapshot = new { existing.DeviceName, existing.DeviceTypeId, existing.IsActive };

            var name = dto.DeviceName.Trim();
            var exists = await _repo.ExistsByNameAsync(name, dto.DeviceTypeId, id, ct);
            Guard.EnsureUnique(exists, "Active record with same Device already exists under this Device Type.");

            existing.DeviceName = name;
            existing.DeviceTypeId = dto.DeviceTypeId;
            existing.EditedBy = editedBy;
            existing.EditedAt = DateTime.UtcNow;

            existing = await _repo.UpdateAsync(existing, oldSnapshot, reason, editedBy, ct);
            return new AttendanceDeviceOutDto(existing.DeviceId, existing.DeviceName, existing.DeviceTypeId, existing.IsActive);
        }

        public Task ActivateAsync(int id, bool active, int editedBy, string reason, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reason);
            return _repo.ActivateAsync(id, active, reason, editedBy, ct);
        }
    }
}
