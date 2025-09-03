using HRMS_Domain.Models.DTOs.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IPersonalDataService
    {
        Task<IEnumerable<PersonalDataDto>> GetPersonalDataListAsync(int? userId = null, int? personalId = null);
        Task<bool> CreatePersonalDataAsync(PersonalDatumInDto dto);
        Task<bool> UpdatePersonalDataAsync(PersonalDatumInDto dto);
    }
}
