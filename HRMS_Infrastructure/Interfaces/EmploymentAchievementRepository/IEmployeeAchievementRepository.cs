using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.EmploymentAchievementRepository
{
    public interface IEmployeeAchievementRepository
    {
        Task AddEmployeeAchievement(EmployeeAchievement achievement, int userId, CancellationToken cancellationToken = default);
        Task<EmployeeAchievement> GetEmployeeAchievementById(int achievementId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeAchievement(EmployeeAchievement achievement, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<EmployeeArchievementGetDto>> GetEmployeeAchievements(int userId, int? achievementId = null, CancellationToken cancellationToken = default);
        Task DeleteEmployeeAchievement(EmployeeAchievement achievement, int userId, CancellationToken cancellationToken = default);

        Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken);
        Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken);
        // HR use
        Task UpdateEmployeeAchievement(int achievementId, int statusId, int userId, CancellationToken cancellationToken = default);

        // HR use 
        Task<IEnumerable<EmployeeAchievement>> GetEmployeeAchievementsByStatus(int? achievementId, int statusId, int userId, CancellationToken cancellationToken = default);
    }
}
