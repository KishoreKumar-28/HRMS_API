using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.EmploymentAchievementRepository
{
    public interface IEmployeeAchievementRepository
    {
        Task AddEmployeeAchievement(EmployeeAchievementDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeAchievement(EmployeeAchievementDto dto, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<EmployeeArchievementGetDto>> GetEmployeeAchievements(int userId, int? achievementId = null, CancellationToken cancellationToken = default);
        Task DeleteEmployeeAchievement(int achievementId, int userId, CancellationToken cancellationToken = default);
    }
}
