using HRMS_Domain.Models.DTOs.UserManagement;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IDrivingDataService
    {
        Task<IEnumerable<DrivingDataDto>> GetDrivingDataListAsync(
            int? userId = null,
            int? dlId = null,
            bool? isActive = null,
            CancellationToken ct = default);

        Task<bool> CreateDrivingDataAsync(DrivingDatumInDto dto, CancellationToken ct = default);

        Task<bool> UpdateDrivingDataAsync(DrivingDatumInDto dto, CancellationToken ct = default);

        Task<bool> DeleteDrivingDataAsync(int dlId, int deletedBy, string reasonText, CancellationToken ct = default);
    }
}
