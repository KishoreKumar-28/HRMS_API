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
        Task<PagedResult<EmployeeArchievementGetDto>> GetEmployeeAchievements(int userId, int? achievementId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
        Task DeleteEmployeeAchievement(int achievementId, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeAchievement(int achievementId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<EmployeeAchievement>> GetEmployeeAchievementsByStatus(int? achievementId, int statusId, int userId, CancellationToken cancellationToken = default);
    }
}
