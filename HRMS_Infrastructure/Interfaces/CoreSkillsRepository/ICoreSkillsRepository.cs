using HRMS_Domain.Models.DTOs.CoreSkills;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.CoreSkillsRepository
{
    public interface ICoreSkillsRepository
    {
        Task AddCoreSkill(CoreSkillsDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateCoreSkill(CoreSkillsDto dto, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<CoreSkillsGetDto>> GetCoreSkills(int userId, int? skillId = null, CancellationToken cancellationToken = default);
        Task DeleteCoreSkill(int skillId, int userId, CancellationToken cancellationToken = default);
        Task UpdateCoreSkillStatus(int skillId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<CoreSkill>> GetCoreSkillByStatus(int? skillId, int statusId, int userId, CancellationToken cancellationToken = default);
    }
}
