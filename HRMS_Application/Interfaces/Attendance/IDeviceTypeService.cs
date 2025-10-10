using HRMS_Domain.Models.DTOs.Attendance;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IDeviceTypeService
    {
        Task<PagedResult<DeviceTypeOutDto>> ListAsync(
            bool? isActive,
            string? q,
            int page = 1,
            int pageSize = 12,
            CancellationToken ct = default);
        Task<DeviceTypeOutDto?> GetAsync(int id, CancellationToken ct = default);
        Task<DeviceTypeOutDto> CreateAsync(DeviceTypeCreateDto dto, int createdBy, string reason, CancellationToken ct = default);
        Task<DeviceTypeOutDto> UpdateAsync(int id, DeviceTypeUpdateDto dto, int editedBy, string reason, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, string reason, CancellationToken ct = default);
    }
}
