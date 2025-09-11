using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class DeviceTypeService : IDeviceTypeService
    {
        private readonly IDeviceTypeRepository _repo;
        public DeviceTypeService(IDeviceTypeRepository repo) => _repo = repo;

        public Task<IReadOnlyList<DeviceTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
            => _repo.ListAsync(isActive, q, ct);

        public Task<DeviceTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        { Guard.Positive(id, nameof(id)); return _repo.GetAsync(id, ct); }

        public Task<DeviceTypeOutDto> CreateAsync(DeviceTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.DeviceTypeCode, 30, nameof(dto.DeviceTypeCode));
            Guard.Name(dto.DeviceTypeName, 100, nameof(dto.DeviceTypeName));
            return _repo.CreateAsync(dto, createdBy, reasonText.Trim(), ct);
        }

        public Task<DeviceTypeOutDto> UpdateAsync(int id, DeviceTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.DeviceTypeName, 100, nameof(dto.DeviceTypeName));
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
