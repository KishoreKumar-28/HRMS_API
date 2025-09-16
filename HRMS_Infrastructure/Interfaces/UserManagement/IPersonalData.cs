using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IPersonalData
    {
        Task<IEnumerable<PersonalDataDto>> GetPersonalDataListAsync(int? userId = null, int? personalId = null, bool? IsActive = null, CancellationToken ct = default);
        Task<bool> CreatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct = default);
        Task<bool> UpdatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct = default);
        Task<bool> DeletePersonalDataAsync(int personalId, int deletedBy, string reasonText, CancellationToken ct = default);


    }
}
