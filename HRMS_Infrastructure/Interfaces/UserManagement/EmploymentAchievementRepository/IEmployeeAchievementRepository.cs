using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement.EmploymentAchievementRepository
{
    public interface IEmployeeAchievementRepository
    {
        Task AddEmployeeAchievement(EmployeeAchievement achievement, int userId, CancellationToken cancellationToken = default);
        Task<EmployeeAchievement?> GetEmployeeAchievementById(int achievementId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeAchievement(EmployeeAchievement achievement, int userId, CancellationToken cancellationToken = default);
        Task SoftDeleteUserCourses(int userId, CancellationToken cancellationToken = default);
        Task DeleteEmployeeAchievement(EmployeeAchievement achievement, int userId, CancellationToken cancellationToken = default);
        Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken);
        Task<bool> EmployeeAchievementExistsAsync(int userId, string achievementName, CancellationToken ct);
        Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken);
        // HR use
        Task UpdateEmployeeAchievement(int achievementId, int statusId, int userId, CancellationToken cancellationToken = default);

        // HR use        
        Task<(IEnumerable<EmployeeAchievement> Items, int TotalCount)> GetEmployeeAchievementsAsync(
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
