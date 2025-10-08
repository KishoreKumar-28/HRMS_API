using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement.EmployeeAchievementService
{
    public interface IEmployeeAchievementService
    {
        Task AddEmployeeAchievement(EmployeeAchievementDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeAchievement(EmployeeAchievementDto dto, int userId, CancellationToken cancellationToken = default);        
        Task DeleteEmployeeAchievement(int achievementId, int userId, string reasonText, CancellationToken cancellationToken = default);
        Task UpdateEmployeeAchievement(int achievementId, int statusId, int userId, CancellationToken cancellationToken = default);        

        Task<PagedResult<EmployeeArchievementGetDto>> GetEmployeeAchievementsAsync(
    int userId,
    int? achievementId = null,
    int? targetUserId = null,
    string? searchText = null,
    int? pageNo = 1,
    int? pageSize = 10,
    Guid? companyId = null,
    short? branchId = null,
    CancellationToken cancellationToken = default);
    }
}
