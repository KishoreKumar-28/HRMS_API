using HRMS_Application.Interfaces.EmployeeAchievementService;
using HRMS_Domain.Models.DTOs.EmployeeAchievement;
using HRMS_Infrastructure.Interfaces.EmploymentAchievementRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.EmployeeAchievementService
{
    public class EmployeeAchievementService : IEmployeeAchievementService
    {
        private readonly IEmployeeAchievementRepository _repository;

        public EmployeeAchievementService(IEmployeeAchievementRepository repository)
        {
            _repository = repository;
        }

        public async Task AddEmployeeAchievement(EmployeeAchievementDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if(dto.Equals(null))
            {
                throw new ArgumentNullException(nameof(dto), "EmployeeAchievementDto cannot be null");
            }
            await _repository.AddEmployeeAchievement(dto, userId, cancellationToken);
        }

        public async Task<IEnumerable<EmployeeArchievementGetDto>> GetEmployeeAchievements(int userId, int? achievementId = null, CancellationToken cancellationToken = default)
        {
            return await _repository.GetEmployeeAchievements(userId, achievementId, cancellationToken);
        }

        public async Task UpdateEmployeeAchievement(EmployeeAchievementDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if(dto.Equals(null))
            {
                throw new ArgumentNullException(nameof(dto), "EmployeeAchievementDto cannot be null");
            }
            await _repository.UpdateEmployeeAchievement(dto, userId, cancellationToken);
        }

        public async Task DeleteEmployeeAchievement(int achievementId, int userId, CancellationToken cancellationToken = default)
        {
            if(achievementId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(achievementId), "AchievementId must be greater than zero");
            }
            await _repository.DeleteEmployeeAchievement(achievementId, userId, cancellationToken);
        }
    }
}
