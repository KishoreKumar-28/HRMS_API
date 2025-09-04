using HRMS_Domain.Models.DTOs.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IMaritalData
    {
        Task<IEnumerable<MaritalDataDto>> GetMaritalDataListAsync(int? userId = null, int? maritalInfoId = null);
        Task<bool> CreateMaritalDataAsync(MaritalDatumInDto dto);
        Task<bool> UpdateMaritalDataAsync(MaritalDatumInDto dto);
    }
}
