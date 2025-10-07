using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IPunchModeRepository
    {
        Task<IReadOnlyList<PunchModeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<PunchModeMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsByCodeOrNameAsync(string code, string name, int? excludeId = null, CancellationToken ct = default);
        Task<PunchModeMaster> CreateAsync(PunchModeMaster entity, string reason, int userId, CancellationToken ct = default);
        Task<PunchModeMaster> UpdateAsync(PunchModeMaster oldEntity, PunchModeMaster updatedEntity, string reason, int userId, CancellationToken ct = default);
        Task ActivateAsync(PunchModeMaster oldEntity, PunchModeMaster updatedEntity, string reason, int userId, CancellationToken ct = default);
        Task DeleteAsync(PunchModeMaster oldEntity, PunchModeMaster updatedEntity, string reason, int userId, CancellationToken ct = default);
    }
}
