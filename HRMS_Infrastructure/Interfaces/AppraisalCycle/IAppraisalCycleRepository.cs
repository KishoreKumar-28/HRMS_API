using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.AppraisalCycle
{
    public interface IAppraisalCycleRepository
    {
        Task AddCycleAsync(AppraisalCycleMaster entity, CancellationToken ct = default);
        Task<List<AppraisalCycleMaster>> GetCyclesWithQuartersAsync(Guid companyId, CancellationToken ct);
        Task<AppraisalCycleMaster?> GetCycleByIdAsync(int cycleId, CancellationToken ct);
        Task<AppraisalCycleMaster?> GetCycleByIdWithQuartersAsync(int cycleId, Guid companyId, CancellationToken ct);
        Task<(List<AppraisalCycleMaster> Cycles, int TotalCount)>
            GetCyclesAsync(
            Guid companyId,
            int? cycleId,
            string? search,
            int? year,
            int pageNo,
            int pageSize,
            CancellationToken ct);

        Task UpdateCycleAsync(AppraisalCycleMaster cycle, CancellationToken ct);
        Task<bool> CycleNameExistsAsync(
            Guid companyId,
            string cycleName,
            CancellationToken ct);

        Task<bool> FinancialYearExistsAsync(
    Guid companyId,
    int startYear,
    int endYear,
    int? excludeCycleId,
    CancellationToken ct);
    }
}
