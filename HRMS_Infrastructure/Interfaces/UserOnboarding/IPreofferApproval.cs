using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserOnboarding
{
    public interface IPreofferApproval
    {
        Task<long> AddAsync(PreofferApproval entity, CancellationToken ct = default);
        Task UpdateAsync(PreofferApproval entity, CancellationToken ct = default);
        Task<bool> ExistsAsync(long preofferEmpDocId, CancellationToken ct = default);

        Task<List<PreofferApproval>> GetPreofferApprovalsListAsync(
    long? preofferEmpDocId = null,
    long? preofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null,
    CancellationToken ct = default);
        Task<PreofferApproval?> GetByIdAsync(long approvalId, CancellationToken ct = default);
        Task<List<PreofferApproval>> GetPreofferApprovalsAllAsync(Guid companyId, CancellationToken ct = default);
        Task<List<PreofferApproval>> GetPreofferApprovalsUsersAsync(int userId, int masterId, CancellationToken ct = default);
    }
}