using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceDeviceService : IAttendanceDeviceService
    {
        private readonly IAttendanceDeviceRepository _repo;
        public AttendanceDeviceService(IAttendanceDeviceRepository repo) => _repo = repo;

        public Task<IReadOnlyList<AttendanceDeviceOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendanceDeviceService.ListAsync | IsActive={isActive} Query={q}");
            return _repo.ListAsync(isActive, q, ct);
        }

        public Task<AttendanceDeviceOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            return _repo.GetAsync(id, ct);
        }

        public Task<AttendanceDeviceOutDto> CreateAsync(AttendanceDeviceCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.DeviceName, 100, nameof(dto.DeviceName));
            Guard.Positive(dto.DeviceTypeId, nameof(dto.DeviceTypeId));

            return _repo.CreateAsync(dto, createdBy, reasonText.Trim(), ct);
        }

        public Task<AttendanceDeviceOutDto> UpdateAsync(int id, AttendanceDeviceUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.DeviceName, 100, nameof(dto.DeviceName));
            Guard.Positive(dto.DeviceTypeId, nameof(dto.DeviceTypeId));

            return _repo.UpdateAsync(id, dto, editedBy, reasonText.Trim(), ct);
        }

        public Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            return _repo.ActivateAsync(id, active, editedBy, reasonText.Trim(), ct);
        }

        public Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            return _repo.SoftDeleteAsync(id, editedBy, reasonText.Trim(), ct);
        }
    }
}
