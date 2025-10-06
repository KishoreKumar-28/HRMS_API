using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IPunchTypeRepository
    {
        Task<IReadOnlyList<PunchTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<PunchTypeMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsByCodeOrNameAsync(string code, string name, int? excludeId = null, CancellationToken ct = default);
        Task<PunchTypeMaster> CreateAsync(PunchTypeMaster entity, string reason, int userId, CancellationToken ct = default);
        Task<PunchTypeMaster> UpdateAsync(PunchTypeMaster oldEntity, PunchTypeMaster updatedEntity, string reason, int userId, CancellationToken ct = default);
        Task ActivateAsync(PunchTypeMaster oldEntity, PunchTypeMaster updatedEntity, string reason, int userId, CancellationToken ct = default);
        Task DeleteAsync(PunchTypeMaster oldEntity, PunchTypeMaster updatedEntity, string reason, int userId, CancellationToken ct = default);
    }
}
