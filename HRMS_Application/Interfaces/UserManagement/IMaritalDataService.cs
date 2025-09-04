using HRMS_Domain.Models.DTOs.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IMaritalDataService
    {
        Task<IEnumerable<MaritalDataDto>> GetMaritalDataListAsync(int? userId = null, int? maritalInfoId = null);
        Task<bool> CreateMaritalDataAsync(MaritalDatumInDto dto);
        Task<bool> UpdateMaritalDataAsync(MaritalDatumInDto dto);
    }
}
