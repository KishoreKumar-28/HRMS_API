using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Application.Interfaces.Reimbursement
{
    public interface IRelocationAllowanceService
    {
        Task<int> CreateAsync(RelocationAllowanceDto dto, int userId, Guid companyId, short branchId, CancellationToken cancellationToken = default);
        Task UpdateAsync(int id, RelocationAllowanceDto dto, int userId, CancellationToken cancellationToken = default);
        Task<RelocationAllowanceDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<RelocationAllowanceDto> Items, int TotalCount)> GetAllAsync(
               Guid companyId,
               string? searchBillNo,
               int pageNumber,
               int pageSize,
               CancellationToken cancellationToken = default); Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default);
        Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default);
        Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default);
        Task<IEnumerable<RelocationAllowanceDto>> GetPendingReimbursementsAsync(int userId, CancellationToken cancellationToken = default);
        Task<int> GetStatusIdByNameAsync(string statusName, CancellationToken cancellationToken = default);
        Task<int> GetCurrentStatusIdAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateStatusAsync(int id, int newStatusId, int approvedByUserId, CancellationToken cancellationToken);
    }
}
