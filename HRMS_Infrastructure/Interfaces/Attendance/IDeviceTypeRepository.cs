using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IDeviceTypeRepository
    {
        Task<IReadOnlyList<DeviceTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<DeviceTypeMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<DeviceTypeMaster> CreateAsync(DeviceTypeMaster entity, CancellationToken ct = default);
        Task<DeviceTypeMaster> UpdateAsync(DeviceTypeMaster entity, CancellationToken ct = default);
        Task DeleteAsync(DeviceTypeMaster entity, CancellationToken ct = default);
    }
}
