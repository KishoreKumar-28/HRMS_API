using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.Pagination;
using static HRMS_Application.Services.UserManagement.DrivingDataService;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IDrivingDataService
    {
        Task<PagedResult<DrivingDataDto>> GetDrivingDataListAsync(
       int loggedInUserId,
       int? userId = null,
       int? dlId = null,
       bool? isActive = null,
       string? searchText = null,
       int pageNo = 1,
       int pageSize = 10,
       CancellationToken ct = default);

        // Create new driving data
        Task<bool> CreateDrivingDataAsync(DrivingDatumInDto dto, int loggedInUserId, CancellationToken ct = default);

        // Update existing driving data
        Task<bool> UpdateDrivingDataAsync(DrivingDatumInDto dto, int loggedInUserId, CancellationToken ct = default);

        // Soft delete driving data
        Task<bool> DeleteDrivingDataAsync(int dlId, int loggedInUserId, string reasonText, CancellationToken ct = default);
        Task<PagedResult<DrivingDataDto>> GetDrivingDataListPagedAsync(string? searchText = null, int? userId = null, int? dlId = null, bool? isActive = null, int? pageNo = 1, int? pageSize = 10, CancellationToken ct = default);
    }
}
