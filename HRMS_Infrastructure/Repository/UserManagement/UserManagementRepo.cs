using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Errors.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class UserManagementRepo:IUserManagement
    {
        private readonly HRMSDbContext _hRMSDbContext;
       
        public UserManagementRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;

        }
              public async Task<IEnumerable<User>> GetUserListAsync(Guid? companyId=null,
 int? branchId = null,
 int? userId = null,
 string? userName = null,
 int? departmentId = null,
 int? teamId = null,
 int? reportingToId = null,
 bool? isActive = null,
 CancellationToken ct = default)
        {
            var query = _hRMSDbContext.Users.AsQueryable();
            if (companyId.HasValue) query = query.Where(u => u.CompanyId == companyId);
            if (branchId.HasValue) query = query.Where(u => u.BranchId == branchId);
            if (userId.HasValue) query = query.Where(u => u.UserId == userId);
            if (!string.IsNullOrWhiteSpace(userName)) query = query.Where(u => u.UserName.Contains(userName));
            if (departmentId.HasValue) query = query.Where(u => u.DepartmentId == departmentId);
            if (teamId.HasValue) query = query.Where(u => u.TeamId == teamId);
            if (reportingToId.HasValue) query = query.Where(u => u.ReportingTo == reportingToId);
            if (isActive.HasValue) query = query.Where(u => u.IsActive == isActive);

            // Get Role Ids for Super Admin, Company Admin, Temp User
            var superAdminRoleId = await _hRMSDbContext.Roles
                .Where(r => r.RoleName == "Super Admin")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);

            var companyAdminRoleId = await _hRMSDbContext.Roles
                .Where(r => r.RoleName == "Company Admin")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);

            var tempUserRoleId = await _hRMSDbContext.Roles
                .Where(r => r.RoleName == "Temp User")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);

            var dummyUserRoleId = await _hRMSDbContext.Roles
                .Where(r => r.RoleName == "Dummy User")
                .Select(r => r.RoleId)
                .FirstOrDefaultAsync(ct);

            // Exclude users with these roles
            query = query.Where(u => u.RoleId != superAdminRoleId && u.RoleId != companyAdminRoleId && u.RoleId != tempUserRoleId && u.RoleId != dummyUserRoleId);

            return await query
                .Include(u => u.Company)
                .Include(u => u.Role)
                .Include(u => u.Branch)
                .Include(u => u.Department)
                .Include(u => u.Team)
                .Include(u => u.Designation)
                .Include(u => u.ReportingToNavigation)
                .Include(u => u.Shift)
                .Include(u => u.CreatedByNavigation)
                .Include(u => u.EditedByNavigation)
                .Include(u => u.EmpType)
                //.Include(u => u.ReasonId) 
                .Include(u => u.Grade)
                .ToListAsync(ct);
        }


        public async Task<User?> GetByIdAsync(int userId, CancellationToken ct)
        {
           var user=  await _hRMSDbContext.Users
                .Include(u => u.Department)
                .Include(u => u.Designation)
                .Include(u => u.Role)
                .Include(u => u.ReportingToNavigation)
                .Include(u => u.Company)
                .Include(u => u.Team)
                .Include(u => u.Branch!).ThenInclude(u => u.BranchAddresses)
                .Include(u => u.EmpType)
                .Include(u => u.Grade)
                //.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId, ct);
            if (user == null)
                throw new NotFoundException($"User with ID {userId} not found.");

            if (user.Branch == null)
                throw new NotFoundException($"Branch not found for user {user.UserName}.");

            if (user.Branch.BranchAddresses == null || !user.Branch.BranchAddresses.Any())
                throw new NotFoundException($"No branch addresses found for branch '{user.Branch.BranchName}'.");
            return user;
        }

        public async Task<bool> ExistsAsync(string email, string userName, string? employeeCode, CancellationToken ct)
        {
            return await _hRMSDbContext.Users.AnyAsync(u =>
                u.Email == email || u.UserName == userName ||
                (!string.IsNullOrEmpty(employeeCode) && u.EmployeeCode == employeeCode), ct);
        }

        public async Task<bool> ExistsAsync(
    string email,
    string userName,
    string employeeCode,
    int? excludeUserId = null,  
    CancellationToken ct = default)
        {
            var query = _hRMSDbContext.Users
                .Where(u => u.Email == email || u.UserName == userName || u.EmployeeCode == employeeCode);

            // Exclude the current user from the check
            if (excludeUserId.HasValue)
            {
                query = query.Where(u => u.UserId != excludeUserId.Value);
            }

            return await query.AnyAsync(ct);
        }
        public async Task<bool> ExistsNewUserAsync(
    string email,
    string userName,
    string employeeCode,
    CancellationToken ct = default)
        {
          
            return await _hRMSDbContext.Users
                .AnyAsync(u =>
                    u.Email == email ||
                    u.UserName == userName ||
                    u.EmployeeCode == employeeCode,
                    ct);
        }

        public async Task<bool> ExistsUserNameAsync(
    string userName,
    CancellationToken ct = default)
        {

            return await _hRMSDbContext.Users
                .AnyAsync(u =>
                    u.UserName == userName,
                    ct);
        }
        public async Task<bool> ExistsUserEmailAsync(
    string email,
    CancellationToken ct = default)
        {
       
            return await _hRMSDbContext.Users
                .AnyAsync(u =>
                    u.Email == email, 
                    ct);
        }
        public async Task<bool> ExistsUserPersonalEmailAsync(
   string personalEmail,
   CancellationToken ct = default)
        {

            return await _hRMSDbContext.Users
                .AnyAsync(u =>
                    u.PersonalEmail == personalEmail,
                    ct);
        }
        public async Task<bool> ExistsUserEmployeeCodeAsync(
    string EmployeeCode,
    CancellationToken ct = default)
        {
            
            return await _hRMSDbContext.Users
                .AnyAsync(u =>
                    u.EmployeeCode == EmployeeCode,
                    ct);
        }


        public async Task<bool> ExcludeUserUserNameAsync(
    string userName,
    int? excludeUserId = null,
    CancellationToken ct = default)
        {
            var query = _hRMSDbContext.Users.AsNoTracking()
                .Where(u => u.UserName == userName);

            if (excludeUserId is int id)
                query = query.Where(u => u.UserId != id);

            return await query.AnyAsync(ct);
        }
        public async Task<bool> ExcludeUserEmployeeCodeAsync(
    string employeeCode,
    int? excludeUserId = null,
    CancellationToken ct = default)
        {
            var query = _hRMSDbContext.Users.AsNoTracking()
                .Where(u => u.EmployeeCode == employeeCode); 

            if (excludeUserId is int id)
                query = query.Where(u => u.UserId != id);

            return await query.AnyAsync(ct);
        }

        public async Task<bool> ExcludeUserEmailExistsAsync(
    string email,
    int? excludeUserId = null,
    CancellationToken ct = default)
        {
            var query = _hRMSDbContext.Users.AsNoTracking()
                .Where(u => u.Email == email);

            if (excludeUserId is int id)
                query = query.Where(u => u.UserId != id);

            return await query.AnyAsync(ct);
        }

        public async Task<bool> ExcludeUserPersonalEmailAsync(
  string personalEmail,
      int? excludeUserId = null,
  CancellationToken ct = default)
        {

            var query = _hRMSDbContext.Users.AsNoTracking()
                .Where(u =>
                    u.PersonalEmail == personalEmail
                    );
            if (excludeUserId is int id)
                query = query.Where(u => u.UserId != id);
            return await query.AnyAsync(ct);
        }

        public async Task<int> AddAsync(User entity, CancellationToken ct)
        {
            _hRMSDbContext.Users.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
            return entity.UserId;
        }

        public async Task UpdateAsync(User entity, CancellationToken ct)
        {
            _hRMSDbContext.Users.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }
        public IQueryable<User> GetUserListQueryable(Guid? companyId=null, string? searchText = null,
            int? branchId = null,
            int? userId = null,
            string? userName = null,
            int? departmentId = null,
            int? teamId = null,
            int? reportingToId = null,
            bool? isActive = null)
        {
            var query = _hRMSDbContext.Users
                .AsNoTracking()
                .Include(u => u.Company)
                .Include(u => u.Role)
                .Include(u => u.Branch)
                .Include(u => u.Department)
                .Include(u=>u.Designation)
                .Include(u => u.Team)
                .Include(u => u.Shift)
                .Include(u => u.CreatedByNavigation)
                .Include(u => u.EditedByNavigation)
                .Include(u=>u.EmpType)
                .Include(u => u.ReportingToNavigation)
                .Include(u=> u.Grade)
                .AsQueryable();

            if (companyId.HasValue && companyId != Guid.Empty)
                query = query.Where(u => u.CompanyId == companyId.Value);

            if (branchId.HasValue)
                query = query.Where(u => u.BranchId == branchId.Value);

            if (userId.HasValue)
                query = query.Where(u => u.UserId == userId.Value);

            if (!string.IsNullOrWhiteSpace(userName))
                query = query.Where(u => EF.Functions.ILike(u.UserName, $"%{userName}%"));

            if (departmentId.HasValue)
                query = query.Where(u => u.DepartmentId == departmentId.Value);

            if (teamId.HasValue)
                query = query.Where(u => u.TeamId == teamId.Value);

            if (reportingToId.HasValue)
                query = query.Where(u => u.ReportingTo == reportingToId.Value);

            if (isActive.HasValue)
                query = query.Where(u => u.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(u =>
                    (u.Company != null && EF.Functions.ILike(u.Company.CompanyId.ToString(), $"%{searchText}%")) ||
                    (u.Role != null && EF.Functions.ILike(u.Role.RoleName, $"%{searchText}%")) ||
                    (u.Branch != null && EF.Functions.ILike(u.Branch.BranchName, $"%{searchText}%")) ||
                    (u.Department != null && EF.Functions.ILike(u.Department.DepartmentName, $"%{searchText}%")) ||
                    (u.Team != null && EF.Functions.ILike(u.Team.TeamName, $"%{searchText}%")) ||
                    (u.Shift != null && EF.Functions.ILike(u.Shift.ShiftName, $"%{searchText}%")) ||
                    EF.Functions.ILike(u.UserName, $"%{searchText}%") ||
                    EF.Functions.ILike(u.Email, $"%{searchText}%") ||
                    (u.PersonalEmail!=null && EF.Functions.ILike(u.PersonalEmail, $"%{searchText}%")) ||
                    (u.EmployeeCode != null && EF.Functions.ILike(u.EmployeeCode, $"%{searchText}%")) 
                );
            }

            return (IQueryable<User>)query;
        }
        public async Task<ContactAddress?> GetUserContactAsync(int userId, CancellationToken ct)
        {
            return await _hRMSDbContext.ContactAddresses
                .Include(c => c.User)
                .Include(c=>c.State)
                .Include(c => c.Country)
                .Include(c => c.City)
                .Include(c=>c.PermanentCity)
                .Include(c => c.PermanentState)
                .Include(c => c.PermanentCountry)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive == true, ct);
        }

        public async Task<IEnumerable<EmployeeFamily>> GetUserFamilyAsync(int userId, CancellationToken ct)
        {
            return await _hRMSDbContext.EmployeeFamilies
                .AsNoTracking()
                .Where(f => f.UserId == userId && f.IsActive == true)
                .ToListAsync(ct);
        }
        /// <summary>
        /// Gets language skills for a user.
        /// </summary>
        public async Task<IEnumerable<LanguageDatum>> GetLanguageSkillsAsync(int userId, CancellationToken ct)
        {
            return await _hRMSDbContext.LanguageData
                .Include(ld => ld.Language)
                .Include(lv=> lv.Status)
                .AsNoTracking()
                .Where(ld => ld.UserId == userId && ld.IsActive == true)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Gets core skills for a user.
        /// </summary>
        public async Task<IEnumerable<CoreSkill>> GetCoreSkillsAsync(int userId, CancellationToken ct)
        {
            return await _hRMSDbContext.CoreSkills
                .AsNoTracking()
                .Include(x => x.Status)
                .Where(cs => cs.UserId == userId && cs.IsActive == true)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Gets memberships for a user.
        /// </summary>
        public async Task<IEnumerable<Membership>> GetMembershipsAsync(int userId, CancellationToken ct)
        {
            return await _hRMSDbContext.Memberships
                .Include(m=>m.StatusNavigation)
                .AsNoTracking()
                .Where(m => m.UserId == userId && m.IsActive == true)
                .ToListAsync(ct);
        }

        /// <summary>
        /// Gets achievements for a user.
        /// </summary>
        public async Task<IEnumerable<EmployeeAchievement>> GetAchievementsAsync(int userId, CancellationToken ct)
        {
            return await _hRMSDbContext.EmployeeAchievements
                .Include(a => a.AchievementType)
                .AsNoTracking()
                .Include(a => a.Status)
                .Where(a => a.UserId == userId && a.IsActive == true)
                .ToListAsync(ct);
        }

        public async Task<(List<EmployeeReference> References, List<EmployeeBankInfo> BankInfos, List<IdentificationDetail> Identifications)> GetEmployeeProfileByUserAsync(int userId, CancellationToken ct = default)
        {
            var references = await _hRMSDbContext.EmployeeReferences
            .AsNoTracking()
            .Include(r => r.CreatedByNavigation)
            .Include(r => r.EditedByNavigation)
            .Include(r => r.User)
            .Include(r => r.Status)
            .Where(r => r.IsActive == true && r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

            var bankInfos = await _hRMSDbContext.EmployeeBankInfos
            .AsNoTracking()
            .Include(b => b.CreatedByNavigation)
            .Include(b => b.EditedByNavigation)
            .Include(b => b.Status)
            .Where(b => b.IsActive == true && b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);

            var identifications = await _hRMSDbContext.IdentificationDetails
         .AsNoTracking()
         .Include(i => i.CreatedByNavigation)
         .Include(i => i.EditedByNavigation)
         .Where(i => i.IsActive == true && i.UserId == userId)
         .OrderByDescending(i => i.CreatedAt)
         .ToListAsync(ct);

            return (references, bankInfos, identifications);

        }
        public async Task<(IEnumerable<EmployeeQualification>, IEnumerable<EmployeeOtherCourse>, IEnumerable<CertificationCourse>)>
        GetEmployeeEducationDetailsAsync(int userId, CancellationToken ct = default)
        {
            var qualifications = await _hRMSDbContext.EmployeeQualifications
                .Where(q => q.UserId == userId)
                .Include(q => q.Status)
                .Include(q => q.CreatedByNavigation)
                .Include(q => q.EditedByNavigation)
                .ToListAsync(ct);

            var otherCourses = await _hRMSDbContext.EmployeeOtherCourses
                .Where(c => c.UserId == userId)
                .Include(c => c.StatusNavigation)
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .ToListAsync(ct);

            var certificationCourses = await _hRMSDbContext.CertificationCourses
                .Where(c => c.UserId == userId)
                .Include(c => c.Status)
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.User)
                .ToListAsync(ct);

            return (qualifications, otherCourses, certificationCourses);
        }


        public async Task<List<(User User, string DepartmentName, short DepartmentId)>> GetUsersHierarchyAsync(
            Guid companyId,
            CancellationToken ct = default)
        {
            var users = await _hRMSDbContext.Users
                .AsNoTracking()
                .Include(u => u.Department)
                .Include(u => u.Designation)
                .Where(u => u.CompanyId == companyId && u.IsActive == true)
                .ToListAsync(ct);

            var result = new List<(User User, string DepartmentName, short DepartmentId)>();

            foreach (var u in users)
            {
                if (u.Department == null)
                {
                    throw new NotFoundException($"Department not found for user '{u.UserName}' (EmployeeCode: {u.EmployeeCode}).");
                }

                result.Add((
                    new User
                    {
                        UserId = u.UserId,
                        UserName = u.UserName,
                        EmployeeCode = u.EmployeeCode,
                        DesignationId = u.DesignationId,
                        Designation = u.Designation,
                        ReportingTo = u.ReportingTo,
                        ProfileImage = u.ProfileImage,
                        DepartmentId = u.DepartmentId
                    },
                    u.Department.DepartmentName,
                    u.Department.DepartmentId
                ));
            }

            return result;
        }

        public async Task<List<Role>> GetSuperAdminRolesAsync(Guid companyId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.Roles
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && r.IsActive == true && r.IsSuperAdmin==true)
                .ToListAsync(ct);
        }
        public async Task<List<Role>> GetRolesAsync(Guid companyId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.Roles
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && r.IsActive == true)
                .ToListAsync(ct);
        }

        public async Task<bool> HasMdAndCeoRolesAsync(Guid companyId, int roleId, CancellationToken ct = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid CompanyId.", nameof(companyId));

            if (roleId <= 0)
                throw new ArgumentException("Invalid RoleId.", nameof(roleId));

            // Normalize target role names
            var targetRoles = new[] { ManagementRoleConstants.MDRole, ManagementRoleConstants.CEORole };

            // Fetch active roles of this company
            var roles = await _hRMSDbContext.Roles
                .AsNoTracking()
                .Where(r => r.CompanyId == companyId && r.IsActive==true)
                .Select(r => new { r.RoleId, RoleName = r.RoleName.ToUpper() })
                .ToListAsync(ct);

           
            // Check whether the provided RoleId corresponds to either MD or CEO
            bool isTargetRole = roles.Any(r => r.RoleId == roleId && targetRoles.Contains(r.RoleName));

            // Return true only if both exist AND given RoleId belongs to one of them
            return  isTargetRole;
        }

        public async Task<string> GetUserNameByIdAsync(int userId, CancellationToken ct)
        {
            return await _hRMSDbContext.Users
                .Where(u => u.UserId == userId)
                .Select(u => u.UserName)
                .FirstOrDefaultAsync(ct) ?? string.Empty;
        }

        public async Task<List<int>> GetUsersWithPermissionAsync(
    string permissionName,
    Guid companyId,
    CancellationToken ct = default)
        {
            return await (
                from user in _hRMSDbContext.Users
                join role in _hRMSDbContext.Roles on user.RoleId equals role.RoleId
                join rolePermission in _hRMSDbContext.RolePermissions on role.RoleId equals rolePermission.RoleId
                join permission in _hRMSDbContext.Permissions on rolePermission.PermissionId equals permission.PermissionId
                where permission.PermissionName == permissionName
                      && user.CompanyId == companyId
                      && user.IsActive == true
                select user.UserId
            )
            .Distinct()
            .ToListAsync(ct);
        }
        public async Task<User?> GetTempUserAsync(int userId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.Users
                .Include(u => u.EmpType)
                .Where(u => u.UserId == userId && u.EmpType!=null
                         && u.EmpType.IsActive
                         && EF.Functions.ILike(u.EmpType.EmpTypeName, "%Temp%"))
                .FirstOrDefaultAsync(ct);
        }

        public async Task<bool> IsTemporaryUserAsync(int userId, CancellationToken ct = default)
        {
            return await (from u in _hRMSDbContext.TempUsers
                          join et in _hRMSDbContext.EmployeeTypes
                              on u.EmpTypeId equals et.EmpTypeId
                          where u.TempUserId == userId
                                && et.IsActive
                                && EF.Functions.ILike(et.EmpTypeName, "%Temp%")
                          select u)
                         .AnyAsync(ct);
        }

        public async Task<IEnumerable<TempUser>> GetTempUserListAsync(Guid? companyId = null,
int? branchId = null,
int? userId = null,
string? userName = null,
int? departmentId = null,
int? teamId = null,
int? reportingToId = null,
bool? isActive = null,
CancellationToken ct = default)
        {
            var query = _hRMSDbContext.TempUsers.AsQueryable();
            if (companyId.HasValue) query = query.Where(u => u.CompanyId == companyId);
            if (branchId.HasValue) query = query.Where(u => u.BranchId == branchId);
            if (userId.HasValue) query = query.Where(u => u.TempUserId == userId);
            if (!string.IsNullOrWhiteSpace(userName)) query = query.Where(u => u.UserName.Contains(userName));
            if (departmentId.HasValue) query = query.Where(u => u.DepartmentId == departmentId);
            
            if (isActive.HasValue) query = query.Where(u => u.IsActive == isActive);

            return await query
                .Include(u => u.Company)
                .Include(u => u.Role)
                .Include(u => u.Branch)
                .Include(u => u.Department)
                //.Include(u => u.Team)
                //.Include(u => u.Designation)
                //.Include(u => u.ReportingToNavigation)
                //.Include(u => u.Shift)
                //.Include(u => u.CreatedByNavigation)
                //.Include(u => u.EditedByNavigation)
                .Include(u => u.EmpType)
                .Include(u=>u.Candidate)
                //.Include(u => u.ReasonId) 
                //.Include(u => u.Grade)
                .ToListAsync(ct);
        }

        public async Task<TempUser?> GetTempUserByIdAsync(int userId, CancellationToken ct)
        {
            var user = await _hRMSDbContext.TempUsers
                 .Include(u => u.Department)
                  .Include(u => u.Branch)
                 .Include(u => u.Role)
                 .Include(u => u.Company)
                 .Include(u => u.EmpType)
                             .Include(u => u.Candidate)
                 //.AsNoTracking()
                 .FirstOrDefaultAsync(u => u.TempUserId == userId && u.IsActive==true, ct);
            if (user == null)
                throw new NotFoundException($"User with ID {userId} not found.");

            return user;
        }

        public async Task<TempUser?> GetTempUserByCandidateIdAsync(int candidateId, CancellationToken ct)
        {
            var user = await _hRMSDbContext.TempUsers
                 .Include(u => u.Department)
                 .Include(u=>u.Branch)
                 .Include(u => u.Role)
                 .Include(u => u.Company)
                 .Include(u => u.EmpType)
                             .Include(u => u.Candidate)
                 //.AsNoTracking()
                 .FirstOrDefaultAsync(u => u.CandidateId == candidateId && u.IsActive == true, ct);
            if (user == null)
                throw new NotFoundException($"User with candidate ID {candidateId} not found.");

            return user;
        }

        public async Task<User?> GetByTempIdAsync(int tempUserId, CancellationToken ct)
        {
            var user = await _hRMSDbContext.Users
                 .Include(u => u.Department)
                 .Include(u => u.Designation)
                 .Include(u => u.Role)
                 .Include(u => u.ReportingToNavigation)
                 .Include(u => u.Company)
                 .Include(u => u.Team)
                 .Include(u => u.Branch!).ThenInclude(u => u.BranchAddresses)
                 .Include(u => u.EmpType)
                 .Include(u => u.Grade)
                 //.AsNoTracking()
                 .FirstOrDefaultAsync(u => u.TempUserId == tempUserId, ct);

            if (user == null)
                return null;

            if (user.Branch == null)
                throw new NotFoundException($"Branch not found for user {user.UserName}.");

            if (user.Branch.BranchAddresses == null || !user.Branch.BranchAddresses.Any())
                throw new NotFoundException($"No branch addresses found for branch '{user.Branch.BranchName}'.");

            return user;
        }

        public async Task<List<User>> GetAllReporteesAsync(int managerId, CancellationToken ct = default)
        {
            // 1. Get manager's company
            var managerCompanyId = await _hRMSDbContext.Users
                .AsNoTracking()
                .Where(u => u.UserId == managerId && u.IsActive == true)
                .Select(u => u.CompanyId)
                .FirstOrDefaultAsync(ct);

            if (managerCompanyId == Guid.Empty)
                return new List<User>();

            // 2. Load only users of the same company
            var companyUsers = await _hRMSDbContext.Users
                .AsNoTracking()
                .Include(u => u.Department)
                .Include(u => u.Team)
                .Include(u => u.Designation)
                .Where(u => u.IsActive == true && u.CompanyId == managerCompanyId)
                .ToListAsync(ct);

            // 3. Build lookup (ManagerId → Users)
            var lookup = companyUsers
                .GroupBy(u => u.ReportingTo)
                .ToDictionary(g => g.Key, g => g.ToList());

            var result = new List<User>();
            var visited = new HashSet<int>(); // 👈 prevents infinite loops

            // 4. Recursive traversal with cycle detection
            void GetSubordinates(int currentManagerId)
            {
                if (!lookup.TryGetValue(currentManagerId, out var subordinates))
                    return;

                foreach (var user in subordinates)
                {
                    // 👇 Stop if this user was already processed
                    if (!visited.Add(user.UserId))
                        continue;

                    result.Add(user);
                    GetSubordinates(user.UserId);
                }
            }

            // Mark manager as visited to avoid self-loop
            visited.Add(managerId);

            GetSubordinates(managerId);
            return result;
        }


        public async Task<List<int>> GetAllReporteeIdsAsync(
    int managerId,
    CancellationToken ct = default)
        {
            // 1. Get manager's company
            var managerCompanyId = await _hRMSDbContext.Users
                .AsNoTracking()
                .Where(u => u.UserId == managerId && u.IsActive == true)
                .Select(u => u.CompanyId)
                .FirstOrDefaultAsync(ct);

            if (managerCompanyId == Guid.Empty)
                return new List<int>();

            // 2. Load minimal user data for the company
            var users = await _hRMSDbContext.Users
                .AsNoTracking()
                .Where(u => u.IsActive == true && u.CompanyId == managerCompanyId)
                .Select(u => new
                {
                    u.UserId,
                    u.ReportingTo
                })
                .ToListAsync(ct);

            // 3. Build lookup: ManagerId → Subordinate UserIds
            var lookup = users
                .GroupBy(u => u.ReportingTo)
                .ToDictionary(g => g.Key, g => g.Select(x => x.UserId).ToList());

            var result = new List<int>();
            var visited = new HashSet<int> { managerId }; // prevent self-loop

            // 4. Recursive traversal
            void Traverse(int currentManagerId)
            {
                if (!lookup.TryGetValue(currentManagerId, out var subordinates))
                    return;

                foreach (var userId in subordinates)
                {
                    if (!visited.Add(userId))
                        continue;

                    result.Add(userId);
                    Traverse(userId);
                }
            }

            Traverse(managerId);
            return result;
        }
    }
}
