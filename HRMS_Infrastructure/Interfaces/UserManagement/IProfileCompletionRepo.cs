using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IProfileCompletionRepo
    {
        Task<PersonalDatum?> GetPersonalInfoAsync(int userId, CancellationToken ct = default);
        Task<MaritalDatum?> GetMaritalInfoAsync(int userId, CancellationToken ct = default);
        Task<MedicalDatum?> GetMedicalInfoAsync(int userId, CancellationToken ct = default);
        Task<LanguageDatum?> GetLanguageInfoAsync(int userId, CancellationToken ct = default);
        Task<CoreSkill?> GetCoreskillsInfoAsync(int userId, CancellationToken ct = default);
        Task<ContactAddress?> GetContactAddressInfoAsync(int userId, CancellationToken ct = default);
        Task<EmployeeFamily?> GetEmployeefamilyInfoAsync(int userId, CancellationToken ct = default);
        Task<EmployeeQualification?> GetEmployeeQualificationInfoAsync(int userId, CancellationToken ct = default);
        Task<EmployeeReference?> GetEmployeeReferencesInfoAsync(int userId, CancellationToken ct = default);
        Task<EmployeeBankInfo?> GetEmployeeBankInfoInfoAsync(int userId, CancellationToken ct = default);
        Task<HRMS_Domain.Models.Entity.IdentificationDetail?> GetIdentificationDetailsInfoInfoAsync(int userId, CancellationToken ct = default);
        Task<PreviousEmployment?> GetPreviousEmploymentInfoInfoAsync(int userId, CancellationToken ct = default);
        Task<User?> GetUserWithProfileImageAsync(int userId, CancellationToken ct = default);
        Task<PassportDatum?> GetPassportDetailsAsync(int userId, CancellationToken ct = default);
        Task<DrivingDatum?> GetDrivingDataDetailsAsync(int userId, CancellationToken ct = default);
        Task<Membership?> GetMembershipDetailsAsync(int userId, CancellationToken ct = default);
        Task<EmployeeOtherCourse?> GetEmployeeOtherCourseAsync(int userId, CancellationToken ct = default);
        Task<HRMS_Domain.Models.Entity.CertificationCourse?> GetCertificationCourse(int userId, CancellationToken ct = default);
        Task<EmployeeAchievement?> GetEmployeeAcheievemnts(int userId, CancellationToken ct = default);
      

    }
}
