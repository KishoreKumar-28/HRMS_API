using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserOnboarding
{
    public interface IPostofferApproval
    {
        Task<long> AddAsync(PostofferApproval entity, CancellationToken ct = default);
        Task UpdateAsync(PostofferApproval entity, CancellationToken ct = default);
        Task<bool> ExistsAsync(long postofferEmpDocId, CancellationToken ct = default);

        Task<List<PostofferApproval>> GetPostofferApprovalsListAsync(
    long? postofferEmpDocId = null,
    long? postofferApprovalId = null,
    bool? isActive = null,
    Guid? companyId = null,
    CancellationToken ct = default);
        Task<PostofferApproval?> GetByIdAsync(long approvalId, CancellationToken ct = default);
        Task<List<PostofferApproval>> GetPostofferApprovalsAllAsync(Guid companyId, string? searchText = null, CancellationToken ct = default);
        Task<List<PostofferApproval>> GetPostofferApprovalsUsersAsync(int userId, int masterId, CancellationToken ct = default);
        Task<int> GetPreofferCompanyDocumentCount(Guid companyId, string type, CancellationToken ct = default);
        Task<int> GetPostofferEmployeeDocumentCount(Guid companyId, string type, int userId, CancellationToken ct = default);
        Task<bool> CheckAllEmployeeDocumentStatusProvided(int userId, Guid companyId, string type, CancellationToken ct = default);
        Task<bool> CheckAllEmployeeDocumentStatusApproved(int userId, Guid companyId, string type, CancellationToken ct = default);
        Task<bool> CheckAnyEmployeeDocumentPreapprovalStatusRejected(int userId, Guid companyId, string type, CancellationToken ct = default);
        Task<bool> CheckAllEmployeeDocumentPreapprovalStatusApproved(int userId, Guid companyId, string type, CancellationToken ct = default);
        Task<PostofferApproval?> GetByEmpDocIdAsync(long empDocId, CancellationToken ct = default);
        Task<bool> CheckAnyEmployeeDocumentStatusProvided(int userId, Guid companyId, string type, CancellationToken ct = default);
        Task<bool> CheckIfExistsAsync(long empDocId, CancellationToken ct = default);
    }
}
