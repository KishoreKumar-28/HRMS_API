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
  
    public class PersonalDataService : IPersonalDataService
    {
        private readonly IPersonalData _personalData;
        public PersonalDataService(IPersonalData personalData)
        {
            _personalData = personalData;
        }

        public async Task<IEnumerable<PersonalDataDto>> GetPersonalDataListAsync(int? userId = null, int? personalId = null, bool? IsActive = null, CancellationToken ct = default)
        {
            return await _personalData.GetPersonalDataListAsync(userId, personalId, IsActive,ct);
        }
        public async Task<bool> CreatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct = default)
        {
            return await _personalData.CreatePersonalDataAsync(dto,ct);
        }
        public async Task<bool> UpdatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct = default)
        {
            return await _personalData.UpdatePersonalDataAsync(dto, ct);
        }
        public async Task<bool> DeletePersonalDataAsync(int personalId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _personalData.DeletePersonalDataAsync(personalId, deletedBy, reasonText, ct);
        }
    }
}
