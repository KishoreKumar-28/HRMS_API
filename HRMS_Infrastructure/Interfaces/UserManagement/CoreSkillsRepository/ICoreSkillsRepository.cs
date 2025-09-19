using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserManagement.CoreSkillsRepository
{
    public interface ICoreSkillsRepository
    {
        Task<CoreSkill?> GetByIdAsync(int skillId, CancellationToken ct = default);
        Task<IEnumerable<CoreSkill>> GetByUserAsync(int userId, int? skillId = null, CancellationToken ct = default);
        Task<IEnumerable<CoreSkill>> GetByStatusAsync(int statusId, int? skillId = null, CancellationToken ct = default);
        Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default);
        Task AddAsync(CoreSkill entity, CancellationToken ct = default);
        Task UpdateAsync(CoreSkill entity, CancellationToken ct = default);
    }
}
