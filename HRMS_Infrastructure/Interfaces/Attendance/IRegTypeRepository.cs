using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IRegTypeRepository
    {
        Task<IReadOnlyList<RegularizationTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<RegularizationTypeMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsByCodeOrNameAsync(string code, string name, int? excludeId = null, CancellationToken ct = default);
        Task<RegularizationTypeMaster> CreateAsync(RegularizationTypeMaster entity, string reason, int userId, CancellationToken ct = default);
        Task<RegularizationTypeMaster> UpdateAsync(RegularizationTypeMaster oldEntity, RegularizationTypeMaster newEntity, string reason, int userId, CancellationToken ct = default);
        Task ActivateAsync(RegularizationTypeMaster oldEntity, RegularizationTypeMaster newEntity, string reason, int userId, CancellationToken ct = default);
        Task DeleteAsync(RegularizationTypeMaster oldEntity, RegularizationTypeMaster newEntity, string reason, int userId, CancellationToken ct = default);
    }
}
