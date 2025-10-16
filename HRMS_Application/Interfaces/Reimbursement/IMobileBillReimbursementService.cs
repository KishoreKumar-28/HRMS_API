using HRMS_Domain.Models.DTOs.Reimbursement;

namespace HRMS_Application.Interfaces.Reimbursement
{
    public interface IMobileBillReimbursementService
    {
        Task<int> CreateAsync(MobileBillReimbursementDto dto, int userId, Guid companyId, short branchId, CancellationToken cancellationToken = default);
        Task UpdateAsync(int id, MobileBillReimbursementDto dto, int userId, CancellationToken cancellationToken = default);
        Task<MobileBillReimbursementDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<MobileBillReimbursementDto> Items, int TotalCount)> GetAllAsync(
               Guid companyId,
               string? searchBillNo = null,
               int pageNumber = 1,
               int pageSize = 10,
               CancellationToken cancellationToken = default); 
        Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default);
        Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default);
        Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default);
        Task<IEnumerable<MobileBillReimbursementDto>> GetPendingReimbursementsAsync(int userId, string statusName, CancellationToken cancellationToken = default);
        Task<int> GetStatusIdByNameAsync(string statusName, CancellationToken cancellationToken);
        Task<int> GetCurrentStatusIdAsync(int reimbursementId, CancellationToken cancellationToken);
        Task UpdateStatusAsync(int reimbursementId, int newStatusId, int approvedByUserId, CancellationToken cancellationToken);
        Task<int> GetCreatorReportingToAsync(int reimbursementId, CancellationToken cancellationToken);
    }
}
