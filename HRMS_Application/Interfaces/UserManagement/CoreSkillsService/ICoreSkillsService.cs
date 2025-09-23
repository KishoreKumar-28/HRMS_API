using HRMS_Domain.Models.DTOs.CoreSkills;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement.CoreSkillsService
{
    public interface ICoreSkillsService
    {
        Task AddCoreSkill(CoreSkillsDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateCoreSkill(CoreSkillsDto dto, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<CoreSkillsGetDto>> GetCoreSkills(int userId, int? skillId = null, CancellationToken cancellationToken = default);
        Task DeleteCoreSkill(int skillId, int userId, CancellationToken cancellationToken = default);
        Task UpdateCoreSkillStatus(int skillId, int statusId, int userId, CancellationToken cancellationToken = default);      

        Task<PagedResult<CoreSkillsGetDto>> GetCoreSkillsByStatus(
            int? statusId,
            int userId,
            int? skillId = null,
            int? targetUserId = null,
            int? pageNo = 1,
            int? pageSize = 10,
            CancellationToken ct = default);
    }
}
