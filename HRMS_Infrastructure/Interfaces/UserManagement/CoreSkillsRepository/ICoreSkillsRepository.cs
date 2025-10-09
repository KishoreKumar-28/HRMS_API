using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserManagement.CoreSkillsRepository
{
    public interface ICoreSkillsRepository
    {
        Task<CoreSkill?> GetByIdAsync(int skillId, CancellationToken ct = default);
        Task<Status?> GetStatusById(int statusId, CancellationToken ct = default);
        Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default);
        Task AddAsync(CoreSkill entity, CancellationToken ct = default);
        Task UpdateAsync(CoreSkill entity, CancellationToken ct = default);
        Task<bool> CoreSkillExistsAsync(int userId, string skillName, CancellationToken ct);
        Task<(IEnumerable<CoreSkill> Skills, int TotalCount)> GetCoreSkillsAsync(
       int userId,
       int? skillId = null,
       int? targetUserId = null,
       string? searchText = null,
       int? pageNo = 1,
       int? pageSize = 10,
       Guid? companyId = null,
       short? branchId = null,
       CancellationToken cancellationToken = default);
    }
}
