using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.AppraisalCycle
{
    public interface IAppraisalCycleRepository
    {
        Task AddCycleAsync(AppraisalCycleMaster entity, CancellationToken ct = default);
        Task<List<AppraisalCycleMaster>> GetCyclesWithQuartersAsync(Guid companyId, CancellationToken ct);
        Task<AppraisalCycleMaster?> GetCycleByIdAsync(int cycleId, CancellationToken ct);
        Task<AppraisalCycleMaster?> GetCycleByIdWithQuartersAsync(int cycleId, Guid companyId, CancellationToken ct);
        Task UpdateCycleAsync(AppraisalCycleMaster cycle, CancellationToken ct);
        Task<bool> CycleExistsAsync(
            Guid companyId,
            string cycleName,
            DateOnly startDate,
            DateOnly endDate,
            CancellationToken ct);
    }
}
