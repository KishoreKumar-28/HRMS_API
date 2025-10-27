using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserOnboarding
{
    public interface IPreofferApproval
    {
        Task<long> AddAsync(PreofferApproval entity, CancellationToken ct = default);
        Task<bool> ExistsAsync(long preofferEmpDocId, CancellationToken ct = default);
        Task<IEnumerable<PreofferApproval>> GetByEmpDocIdAsync(long preofferEmpDocId, CancellationToken ct = default);
        Task<PreofferApproval?> GetByIdAsync(long approvalId, CancellationToken ct = default);
        Task<IEnumerable<PreofferApproval>> GetPreofferApprovalsListAsync(long? preofferEmpDocId = null, long? preofferApprovalId = null, bool? isActive = null, CancellationToken ct = default);
        IQueryable<PreofferApproval> GetPreofferApprovalsQueryable(long? preofferEmpDocId, bool? isActive);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task UpdateAsync(PreofferApproval entity, CancellationToken ct = default);
    }
}