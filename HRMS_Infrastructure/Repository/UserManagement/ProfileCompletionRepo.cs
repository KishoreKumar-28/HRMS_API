using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Xml;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class ProfileCompletionRepo : IProfileCompletionRepo
    {
        private readonly HRMSDbContext _context;

        public ProfileCompletionRepo(HRMSDbContext hRMSDbContext)
        {
            _context = hRMSDbContext;
        }
        public async Task<PersonalDatum?> GetPersonalInfoAsync(int userId, CancellationToken ct = default)
            {
                return await _context.PersonalData
                    .Where(p => p.UserId == userId && p.IsActive == true)
                    .FirstOrDefaultAsync(ct);
            }

            public async Task<MaritalDatum?> GetMaritalInfoAsync(int userId, CancellationToken ct = default)
            {
                return await _context.MaritalData
                    .Where(m => m.UserId == userId && m.IsActive == true)
                    .FirstOrDefaultAsync(ct);
            }

            public async Task<MedicalDatum?> GetMedicalInfoAsync(int userId, CancellationToken ct = default)
            {
                return await _context.MedicalData
                    .Where(m => m.UserId == userId && m.IsActive == true)
                    .FirstOrDefaultAsync(ct);
            }

        public async Task<LanguageDatum?> GetLanguageInfoAsync(int userId, CancellationToken ct = default)
        {
            return await _context.LanguageData
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<CoreSkill?> GetCoreskillsInfoAsync(int userId, CancellationToken ct = default)
        {
            return await _context.CoreSkills
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<ContactAddress?> GetContactAddressInfoAsync(int userId, CancellationToken ct = default)
        {
            return await _context.ContactAddresses
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<EmployeeFamily?> GetEmployeefamilyInfoAsync(int userId, CancellationToken ct = default)
        {
            return await _context.EmployeeFamilies
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<EmployeeQualification?> GetEmployeeQualificationInfoAsync(int userId, CancellationToken ct = default)
        {
            return await _context.EmployeeQualifications
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<EmployeeReference?> GetEmployeeReferencesInfoAsync(int userId, CancellationToken ct = default)
        {
            return await _context.EmployeeReferences
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<EmployeeBankInfo?> GetEmployeeBankInfoInfoAsync(int userId, CancellationToken ct = default)
        {
            return await _context.EmployeeBankInfos
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<IdentificationDetail?> GetIdentificationDetailsInfoInfoAsync(int userId, CancellationToken ct = default)
        {
            return await _context.IdentificationDetails
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<PreviousEmployment?> GetPreviousEmploymentInfoInfoAsync(int userId, CancellationToken ct = default)
        {
            return await _context.PreviousEmployments
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<User?> GetUserWithProfileImageAsync(int userId, CancellationToken ct = default)
        {
            return await _context.Users
                .Where(u => u.UserId == userId
                            && u.IsActive==true
                            && !string.IsNullOrEmpty(u.ProfileImage))
                .FirstOrDefaultAsync(ct);
        }
        public async Task<PassportDatum?> GetPassportDetailsAsync(int userId, CancellationToken ct = default)
        {
            return await _context.PassportData
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<DrivingDatum?> GetDrivingDataDetailsAsync(int userId, CancellationToken ct = default)
        {
            return await _context.DrivingData
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<Membership?> GetMembershipDetailsAsync(int userId, CancellationToken ct = default)
        {
            return await _context.Memberships
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<EmployeeOtherCourse?> GetEmployeeOtherCourseAsync(int userId, CancellationToken ct = default)
        {
            return await _context.EmployeeOtherCourses
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<CertificationCourse?> GetCertificationCourse(int userId, CancellationToken ct = default)
        {
            return await _context.CertificationCourses
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<EmployeeAchievement?> GetEmployeeAcheievemnts(int userId, CancellationToken ct = default)
        {
            return await _context.EmployeeAchievements
                .Where(m => m.UserId == userId && m.IsActive == true)
                .FirstOrDefaultAsync(ct);
        }
        
    }


}

