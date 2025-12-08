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
        Task<List<PreofferApproval>> GetPreofferApprovalsAllAsync(Guid companyId, string? searchText = null, CancellationToken ct = default);
        Task<List<PreofferApproval>> GetPreofferApprovalsUsersAsync(int userId, int masterId, CancellationToken ct = default);
        Task<int> GetPreofferCompanyDocumentCount(Guid companyId, string type, CancellationToken ct = default);
        Task<int> GetPreofferEmployeeDocumentCount(Guid companyId, string type, int userId, CancellationToken ct = default);
        Task<bool> CheckAllEmployeeDocumentStatusProvided(int userId, Guid companyId, string type, CancellationToken ct = default);
        Task<bool> CheckAllEmployeeDocumentStatusApproved(int userId, Guid companyId, string type, CancellationToken ct = default);
        Task<bool> CheckAnyEmployeeDocumentPreapprovalStatusRejected(int userId, Guid companyId, string type, CancellationToken ct = default);
        Task<bool> CheckAllEmployeeDocumentPreapprovalStatusApproved(int userId, Guid companyId, string type, CancellationToken ct = default);
        Task<PreofferApproval?> GetByEmpDocIdAsync(long empDocId, CancellationToken ct = default);
        Task<bool> CheckAnyEmployeeDocumentStatusProvided(int userId, Guid companyId, string type, CancellationToken ct = default);
        Task<bool> CheckIfExists(long empDocId);
    }
}