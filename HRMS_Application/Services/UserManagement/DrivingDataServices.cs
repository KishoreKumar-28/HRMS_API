using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;

namespace HRMS_Application.Services.UserManagement
{
    public class DrivingDataServices : IDrivingDataService
    {
        private readonly IDrivingData _drivingData;

        public DrivingDataServices(IDrivingData drivingData)
        {
            _drivingData = drivingData;
        }

        public async Task<IEnumerable<DrivingDataDto>> GetDrivingDataListAsync(
            int? userId = null,
            int? dlId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            return await _drivingData.GetDrivingDataListAsync(userId, dlId, isActive, ct);
        }

        public async Task<bool> CreateDrivingDataAsync(DrivingDatumInDto dto, CancellationToken ct = default)
        {
            return await _drivingData.CreateDrivingDataAsync(dto, ct);
        }

        public async Task<bool> UpdateDrivingDataAsync(DrivingDatumInDto dto, CancellationToken ct = default)
        {
            return await _drivingData.UpdateDrivingDataAsync(dto, ct);
        }

        public async Task<bool> DeleteDrivingDataAsync(int dlId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _drivingData.DeleteDrivingDataAsync(dlId, deletedBy, reasonText, ct);
        }
    }
}
