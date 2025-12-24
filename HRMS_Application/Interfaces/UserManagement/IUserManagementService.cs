using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IUserManagementService
    {
        Task<IEnumerable<UserDto>> GetUserListAsync(Guid? companyId=null,int? branchId = null, int? userId = null, string? userName = null, int? departmentId = null, int? teamId = null, int? reportingToId = null, bool? IsActive = null, CancellationToken ct = default);
        Task<int> CreateUserAsync(UserInDto dto, CancellationToken ct = default);
        Task<bool> UpdateUserAsync(UserUpdateInDto dto, CancellationToken ct = default);
        Task<bool> DeleteUserAsync(int userId, int deletedBy, string reasonText, CancellationToken ct = default);
        Task<PagedResult<UserDto>> GetUserListPagedAsync(Guid? CompanyId, 
    string? searchText,
    int? userId = null,
    int? pageNo = null,
    int? pageSize = null,
   bool? IsActive = null,
   short? branchId = null,
    CancellationToken ct = default);
        Task<IEnumerable<UserDto>> GetReportListAsync(
    Guid companyId,
    int? branchId,
    int? departmentId,
    CancellationToken ct);
        Task<bool> UpdateUserProfileImageAsync(int userId, string profileImageUrl, CancellationToken ct);
        Task<UserContactFamilyDto?> GetUserContactAndFamilyAsync(int userId, CancellationToken ct);
        Task<UserSkillProfileDto?> GetUserSkillProfileAsync(int userId, CancellationToken ct);
        Task<UserPersonalDataInfoDto?> ViewPersonalUserInfoAsync(int userId, CancellationToken ct);

        Task<EmployeeProfileOthersDto> GetEmployeeProfileAsync(int userId, CancellationToken ct = default);
        Task<EmployeeEducationDetailsDto> GetEmployeeEducationDetailsAsync(int userId, CancellationToken ct = default);
        Task<EmployeePortfolioDto?> GetPortfolioAsync(int userId, CancellationToken ct);
        Task<List<UserHierarchyDto>> GetCompanyEmployeeArchitectureHierarchyAsync(
            Guid companyId,
            CancellationToken ct = default);
        Task<User?> GetUserByIdAsync(int userId, CancellationToken ct);
        Task<IEnumerable<DashboardReportingToDto>> GetDashboardReportingToAsync(
    Guid companyId,
    int UserId,
    CancellationToken ct);
        Task<TempUser?> GetTempUserByIdAsync(int userId, CancellationToken ct);
        Task<TempUser?> GetTempUserByCandidateIdAsync(int candidateId, CancellationToken ct);
        
        /// <summary>
        /// Gets a user by their temporary user ID.
        /// </summary>
        /// <param name="tempUserId">The temporary user ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The user entity if found, otherwise null.</returns>
        Task<User?> GetUserByTempIdAsync(int tempUserId, CancellationToken ct);
        Task<List<User>> GetAllReporteesAsync(int managerId, CancellationToken ct = default);
        Task<List<int>> GetAllReporteeIdsAsync(int managerId, CancellationToken ct = default);
    }
}
