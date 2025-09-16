using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IPunchModeRepository
    {
        Task<IReadOnlyList<PunchModeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<PunchModeMaster?> GetAsync(int id, CancellationToken ct = default);
        Task<PunchModeMaster> CreateAsync(PunchModeMaster entity, CancellationToken ct = default);
        Task<PunchModeMaster> UpdateAsync(PunchModeMaster entity, CancellationToken ct = default);
        Task DeleteAsync(PunchModeMaster entity, CancellationToken ct = default);
    }
}
