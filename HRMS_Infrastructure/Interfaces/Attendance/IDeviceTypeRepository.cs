using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IDeviceTypeRepository
    {
        Task<IReadOnlyList<DeviceTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<DeviceTypeMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsByCodeOrNameAsync(string code, string name, int? excludeId = null, CancellationToken ct = default);
        Task<DeviceTypeMaster> CreateAsync(DeviceTypeMaster entity, string reason, int userId, CancellationToken ct = default);
        Task<DeviceTypeMaster> UpdateAsync(DeviceTypeMaster oldEntity, DeviceTypeMaster newEntity, string reason, int userId, CancellationToken ct = default);
        Task ActivateAsync(DeviceTypeMaster oldEntity, DeviceTypeMaster newEntity, string reason, int userId, CancellationToken ct = default);
        Task DeleteAsync(DeviceTypeMaster oldEntity, DeviceTypeMaster newEntity, string reason, int userId, CancellationToken ct = default);
    }
}
