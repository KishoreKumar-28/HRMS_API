using HRMS_Application.Interfaces.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HRMS_Application.Services.UserManagement.ProfileCompletionService;

namespace HRMS_Application.Services.UserManagement
{

    public class ProfileCompletionService : IProfileCompletionService
    {
        private readonly IProfileCompletionRepo _repo;

        public ProfileCompletionService(IProfileCompletionRepo repo)
        {
            _repo = repo;
        }

        public async Task<int> GetProfileCompletionPercentageAsync(int userId, CancellationToken ct = default)
        {
            int totalSections = 13; 
            int completedSections = 0;
            var personal = await _repo.GetPersonalInfoAsync(userId, ct);
            if (personal != null)
            {
                completedSections++;
            }
            var marital = await _repo.GetMaritalInfoAsync(userId, ct);
            if (marital != null && !string.IsNullOrEmpty(marital.MaritalStatus))
            {
                completedSections++;
            }
            var medical = await _repo.GetMedicalInfoAsync(userId, ct);
            if (medical != null && !string.IsNullOrEmpty(medical.BloodGroup))
            {
                completedSections++;
            }
            var language = await _repo.GetLanguageInfoAsync(userId, ct);
            if (language != null)
            {
                completedSections++;
            }
            var coreskill = await _repo.GetCoreskillsInfoAsync(userId, ct);
            if (coreskill != null)
            {
                completedSections++;
            }
            var contact = await _repo.GetContactAddressInfoAsync(userId, ct);
            if (contact != null)
            {
                completedSections++;
            }
            var family = await _repo.GetEmployeefamilyInfoAsync(userId, ct);
            if (family != null)
            {
                completedSections++;
            }
            var qualification = await _repo.GetEmployeeQualificationInfoAsync(userId, ct);
            if (qualification != null)
            {
                completedSections++;
            }
            var reference = await _repo.GetEmployeeReferencesInfoAsync(userId, ct);
            if (reference != null)
            {
                completedSections++;
            }
            var BankInfo = await _repo.GetEmployeeBankInfoInfoAsync(userId, ct);
            if (BankInfo != null)
            {
                completedSections++;
            }
            var identification = await _repo.GetIdentificationDetailsInfoInfoAsync(userId, ct);
            if (identification != null)
            {
                completedSections++;
            }
            var previousemployement = await _repo.GetPreviousEmploymentInfoInfoAsync(userId, ct);
            if (previousemployement != null)
            {
                completedSections++;
            }
            var uploadphoto = await _repo.GetUserWithProfileImageAsync(userId, ct);
            if (uploadphoto != null)
            {
                completedSections++;
            }
            return (int)((completedSections / (double)totalSections) * 100);
        }

    }
}
