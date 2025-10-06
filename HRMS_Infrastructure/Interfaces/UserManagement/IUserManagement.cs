using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CertCourse = HRMS_Domain.Models.Entity.CertificationCourse;


namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IUserManagement
    {
        
        Task<IEnumerable<User>> GetUserListAsync(Guid? companyId = null,
 int? branchId = null,
 int? userId = null,
 string? userName = null,
 int? departmentId = null,
 int? teamId = null,
 int? reportingToId = null,
 bool? isActive = null,
 CancellationToken ct = default);
        Task<User?> GetByIdAsync(int userId, CancellationToken ct);
        Task<bool> ExistsAsync(
    string email,
    string userName,
    string employeeCode,
    int? excludeUserId = null,  
    CancellationToken ct = default);
        Task<int> AddAsync(User entity, CancellationToken ct);
        Task UpdateAsync(User entity, CancellationToken ct);

 
        IQueryable<User> GetUserListQueryable(string searchText = null,
            int? companyId = null,
            int? branchId = null,
            int? userId = null,
            string? userName = null,
            int? departmentId = null,
            int? teamId = null,
            int? reportingToId = null,
            bool? isActive = null);
        Task<ContactAddress?> GetUserContactAsync(int userId, CancellationToken ct);
        Task<IEnumerable<EmployeeFamily>> GetUserFamilyAsync(int userId, CancellationToken ct);
        Task<IEnumerable<LanguageDatum>> GetLanguageSkillsAsync(int userId, CancellationToken ct);
        Task<IEnumerable<CoreSkill>> GetCoreSkillsAsync(int userId, CancellationToken ct);
        Task<IEnumerable<Membership>> GetMembershipsAsync(int userId, CancellationToken ct);
        Task<IEnumerable<EmployeeAchievement>> GetAchievementsAsync(int userId, CancellationToken ct);

        Task<(List<EmployeeReference> References, List<EmployeeBankInfo> BankInfos)> GetEmployeeProfileByUserAsync(int userId, CancellationToken ct = default);
        Task<(IEnumerable<EmployeeQualification> Qualifications,
      IEnumerable<EmployeeOtherCourse> OtherCourses,
      IEnumerable<CertCourse> CertificationCourses)>
    GetEmployeeEducationDetailsAsync(int userId, CancellationToken ct = default);

        Task<bool> ExistsNewUserAsync(
    string email,
    string userName,
    string employeeCode,
    CancellationToken ct = default);

        Task<List<(User User, string DepartmentName, short DepartmentId)>> GetUsersHierarchyAsync(
            Guid companyId,
            CancellationToken ct = default);
    }
    
}
