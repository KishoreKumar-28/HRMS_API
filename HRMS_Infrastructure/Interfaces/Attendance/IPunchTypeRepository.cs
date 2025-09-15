using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IPunchTypeRepository
    {
        Task<IReadOnlyList<PunchTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<PunchTypeMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<PunchTypeMaster> CreateAsync(PunchTypeMaster entity, CancellationToken ct = default);
        Task<PunchTypeMaster> UpdateAsync(PunchTypeMaster entity, CancellationToken ct = default);
        Task DeleteAsync(PunchTypeMaster entity, CancellationToken ct = default);
    }
}
