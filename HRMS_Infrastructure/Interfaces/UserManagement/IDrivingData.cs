using HRMS_Domain.Models.DTOs.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IDrivingData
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
