using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IRegTypeRepository
    {
        Task<(IReadOnlyList<RegularizationTypeMaster> Items, int TotalCount)> ListAsync(
            bool? isActive,
            string? q,
            int page,
            int pageSize,
            CancellationToken ct = default);
        Task<RegularizationTypeMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken ct = default);
        Task<RegularizationTypeMaster> CreateAsync(RegularizationTypeMaster entity, string reason, int createdBy, CancellationToken ct = default);
        Task<RegularizationTypeMaster> UpdateAsync(RegularizationTypeMaster entity, object oldSnapshot, string reason, int editedBy, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, string reason, int editedBy, CancellationToken ct = default);
    }
}
