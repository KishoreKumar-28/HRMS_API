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

        public async Task<object> GetProfileCompletionDetailsAsync(int userId, CancellationToken ct = default)
        {
            var status = new Dictionary<string, bool>();

            status["PersonalInfo"] = await _repo.GetPersonalInfoAsync(userId, ct) != null;
            //status["MaritalInfo"] = await _repo.GetMaritalInfoAsync(userId, ct) is { MaritalStatus: not null and not "" };
            status["MedicalInfo"] = await _repo.GetMedicalInfoAsync(userId, ct) is { BloodGroup: not null and not "" };
            status["LanguageInfo"] = await _repo.GetLanguageInfoAsync(userId, ct) != null;
            status["CoreSkills"] = await _repo.GetCoreskillsInfoAsync(userId, ct) != null;
            status["ContactAddress"] = await _repo.GetContactAddressInfoAsync(userId, ct) != null;
            status["EmployeeFamily"] = await _repo.GetEmployeefamilyInfoAsync(userId, ct) != null;
            status["EmployeeQualification"] = await _repo.GetEmployeeQualificationInfoAsync(userId, ct) != null;
            status["EmployeeReferences"] = await _repo.GetEmployeeReferencesInfoAsync(userId, ct) != null;
            status["EmployeeBankInfo"] = await _repo.GetEmployeeBankInfoInfoAsync(userId, ct) != null;
            status["IdentificationDetails"] = await _repo.GetIdentificationDetailsInfoInfoAsync(userId, ct) != null;
            status["PreviousEmployment"] = await _repo.GetPreviousEmploymentInfoInfoAsync(userId, ct) != null;
            status["ProfilePhoto"] = await _repo.GetUserWithProfileImageAsync(userId, ct) != null;
            status["PassportDetails"] = await _repo.GetPassportDetailsAsync(userId, ct) != null;
            status["DrivingDetails"] = await _repo.GetDrivingDataDetailsAsync(userId, ct) != null;
            status["MembershipDetails"] = await _repo.GetMembershipDetailsAsync(userId, ct) != null;
            status["OtherCourses"] = await _repo.GetEmployeeOtherCourseAsync(userId, ct) != null;
            status["CertificationCourses"] = await _repo.GetCertificationCourse(userId, ct) != null;
            status["EmployeeAchievements"] = await _repo.GetEmployeeAcheievemnts(userId, ct) != null;

            int total = status.Count;
            int completed = status.Count(x => x.Value);
            int percentage = (int)((completed / (double)total) * 100);

            return new
            {
                ProfileCompletionPercentage = percentage,
                ModuleStatus = status
            };
        }


    }
}
