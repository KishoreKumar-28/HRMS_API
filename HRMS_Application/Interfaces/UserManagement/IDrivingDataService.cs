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

        // Create new driving data
        Task<bool> CreateDrivingDataAsync(DrivingDatumInDto dto, int loggedInUserId, CancellationToken ct = default);

        // Update existing driving data
        Task<bool> UpdateDrivingDataAsync(DrivingDatumInDto dto, int loggedInUserId, CancellationToken ct = default);

        // Soft delete driving data
        Task<bool> DeleteDrivingDataAsync(int dlId, int loggedInUserId, string reasonText, CancellationToken ct = default);
    }
}
