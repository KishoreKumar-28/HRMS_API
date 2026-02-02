using HRMS_Domain.Models.DTOs.AppraisalCycle;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.AppraisalCycle
{
    public interface IAppraisalCycleService
    {
        Task CreateAppraisalCycleAsync(
            AppraisalCycleCreateDto dto,
            int adminUserId,
            Guid companyId,
            CancellationToken ct = default);
        Task<PagedResult<AppraisalCycleGetDto>> GetCyclesAsync(
            int? cycleId,
            string? search,
            int? year,
            int pageNo,
            int pageSize,
            Guid companyId,
            CancellationToken ct);
        Task UpdateCycleNameAsync(AppraisalCycleUpdateDto dto, int adminUserId, CancellationToken ct);
    }
}
