using HRMS_Domain.Models.DTOs.Attendance;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IDeviceTypeService
    {
        Task<IReadOnlyList<DeviceTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<DeviceTypeOutDto?> GetAsync(int id, CancellationToken ct = default);
        Task<DeviceTypeOutDto> CreateAsync(DeviceTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default);
        Task<DeviceTypeOutDto> UpdateAsync(int id, DeviceTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default);
        Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default);
    }
}
