using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IDrivingData
    {
        // Get list of driving data
        Task<(IEnumerable<DrivingDatum> DrivingData, int TotalCount)> GetDrivingDataListAsync(
     int? userId = null,
     int? dlId = null,
     bool? isActive = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default);

        
        Task<DrivingDatum?> GetByIdAsync(int dlId, CancellationToken ct = default);

        // Save new driving data
        Task SaveAsync(DrivingDatum entity, CancellationToken ct = default);

        // Update existing driving data
        Task UpdateAsync(DrivingDatum entity, CancellationToken ct = default);

        // Soft delete driving data
        Task DeleteAsync(DrivingDatum entity, CancellationToken ct = default);
        IQueryable<DrivingDatum> GetDrivingDataQueryable(string? searchText = null, int? userId = null, int? dlId = null, bool? isActive = null);
        Task<IEnumerable<DrivingDatum>> GetByUserIdAsync(int userId, CancellationToken ct = default);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task<bool> IsDuplicateLicenseAsync(DrivingDatumInDto dto, CancellationToken ct = default);
    }

}
