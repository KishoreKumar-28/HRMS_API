using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class DeviceTypeService : IDeviceTypeService
    {
        private readonly IDeviceTypeRepository _repo;
        public DeviceTypeService(IDeviceTypeRepository repo) => _repo = repo;

        public Task<IReadOnlyList<DeviceTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"DeviceTypeService.ListAsync called | IsActive={isActive} Query={q}");
            return _repo.ListAsync(isActive, q, ct);
        }

        public Task<DeviceTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Info($"DeviceTypeService.GetAsync called | Id={id}");
            return _repo.GetAsync(id, ct);
        }

        public Task<DeviceTypeOutDto> CreateAsync(DeviceTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.DeviceTypeCode, 30, nameof(dto.DeviceTypeCode));
            Guard.Name(dto.DeviceTypeName, 100, nameof(dto.DeviceTypeName));

            AppLogger.Info($"DeviceTypeService.CreateAsync | Code={dto.DeviceTypeCode} Name={dto.DeviceTypeName} User={createdBy}");

            return _repo.CreateAsync(dto, createdBy, reasonText.Trim(), ct);
        }

        public Task<DeviceTypeOutDto> UpdateAsync(int id, DeviceTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.DeviceTypeName, 100, nameof(dto.DeviceTypeName));

            AppLogger.Info($"DeviceTypeService.UpdateAsync | Id={id} Name={dto.DeviceTypeName} User={editedBy}");

            return _repo.UpdateAsync(id, dto, editedBy, reasonText.Trim(), ct);
        }

        public Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"DeviceTypeService.ActivateAsync | Id={id} Active={active} User={editedBy}");

            return _repo.ActivateAsync(id, active, editedBy, reasonText.Trim(), ct);
        }

        public Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"DeviceTypeService.DeleteAsync | Id={id} User={editedBy}");

            return _repo.SoftDeleteAsync(id, editedBy, reasonText.Trim(), ct);
        }
    }
}
