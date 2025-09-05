using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class MaritalDataServices:IMaritalDataService
    {
        private readonly IMaritalData _maritalData;
        public MaritalDataServices(IMaritalData maritalData)
        {
            _maritalData = maritalData;
        }

        public async Task<IEnumerable<MaritalDataDto>> GetMaritalDataListAsync(int? userId = null, int? maritalInfoId = null, bool? IsActive = null, CancellationToken ct = default)
        {
            return await _maritalData.GetMaritalDataListAsync(userId, maritalInfoId, IsActive,ct);
        }
        public async Task<bool> CreateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct = default)
        {
            return await _maritalData.CreateMaritalDataAsync(dto, ct);
        }
        public async Task<bool> UpdateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct = default)
        {
            return await _maritalData.UpdateMaritalDataAsync(dto, ct);
        }
        public async Task<bool> DeleteMaritalDataAsync(int maritalInfoId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _maritalData.DeleteMaritalDataAsync(maritalInfoId, deletedBy, reasonText, ct); 
        }
    }
}
