using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IRegTypeRepository
    {
        Task<IReadOnlyList<RegularizationTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<RegularizationTypeMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<RegularizationTypeMaster> CreateAsync(RegularizationTypeMaster entity, CancellationToken ct = default);
        Task<RegularizationTypeMaster> UpdateAsync(RegularizationTypeMaster entity, CancellationToken ct = default);
        Task DeleteAsync(RegularizationTypeMaster entity, CancellationToken ct = default);
    }
}
