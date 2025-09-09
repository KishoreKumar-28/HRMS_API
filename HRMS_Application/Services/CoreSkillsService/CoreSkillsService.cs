using HRMS_Application.Interfaces.CoreSkillsService;
using HRMS_Domain.Models.DTOs.CoreSkills;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.CoreSkillsRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CoreSkillsService
{
    public class CoreSkillsService : ICoreSkillsService
    {
        private readonly ICoreSkillsRepository _repository;

        public CoreSkillsService(ICoreSkillsRepository repository)
        {
            _repository = repository;
        }

        public async Task AddCoreSkill(CoreSkillsDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if(dto == null)
                throw new ArgumentNullException(nameof(dto), "CoreSkillsDto cannot be null.");

            await _repository.AddCoreSkill(dto, userId, cancellationToken);
        }

        public async Task UpdateCoreSkill(CoreSkillsDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "CoreSkillsDto cannot be null.");
            await _repository.UpdateCoreSkill(dto, userId, cancellationToken);
        }

        public async Task<IEnumerable<CoreSkillsGetDto>> GetCoreSkills(int userId, int? skillId = null, CancellationToken cancellationToken = default)
        {
            return await _repository.GetCoreSkills(userId, skillId, cancellationToken);
        }

        public async Task DeleteCoreSkill(int skillId, int userId, CancellationToken cancellationToken = default)
        {
            if(skillId <= 0)
            {
                throw new ArgumentNullException(nameof(skillId));
            }
            await _repository.DeleteCoreSkill(skillId, userId, cancellationToken);
            
        }

        // HR use
        public async Task UpdateCoreSkillStatus(int skillId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if (skillId <= 0)
            {
                throw new ArgumentNullException(nameof(skillId));
            }
            if (statusId <= 0)
            {
                throw new ArgumentNullException(nameof(statusId));
            }
            await _repository.UpdateCoreSkillStatus(skillId, statusId, userId, cancellationToken);
        }

        // HR use
        public async Task<IEnumerable<CoreSkill>> GetCoreSkillByStatus(int? skillId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
            {
                throw new ArgumentException("Invalid status ID.", nameof(statusId));
            }

            return await _repository.GetCoreSkillByStatus(skillId, statusId, userId, cancellationToken);
        }
    }
}
