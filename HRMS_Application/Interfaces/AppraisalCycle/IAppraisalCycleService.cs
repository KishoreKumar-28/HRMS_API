using HRMS_Domain.Models.DTOs.AppraisalCycle;

namespace HRMS_Application.Interfaces.AppraisalCycle
{
    public interface IAppraisalCycleService
    {
        Task CreateAppraisalCycleAsync(
            AppraisalCycleCreateDto dto,
            int adminUserId,
            Guid companyId,
            CancellationToken ct = default);
        Task<List<AppraisalCycleGetDto>> GetCyclesAsync(
            int? cycleId,
            int userId,
            Guid companyId,
            CancellationToken ct);
        Task UpdateCycleNameAsync(AppraisalCycleUpdateDto dto, int adminUserId, CancellationToken ct);
    }
}
