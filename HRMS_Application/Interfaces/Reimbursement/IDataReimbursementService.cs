using HRMS_Domain.Models.DTOs.Reimbursement;

namespace HRMS_Application.Interfaces.Reimbursement
{
    public interface IDataReimbursementService
    {
        Task<int> CreateAsync(DataReimbursementDto dto, int createdBy, Guid companyId, short branchId, CancellationToken cancellationToken = default);
        Task UpdateAsync(int id, DataReimbursementDto dto, int editedBy, CancellationToken cancellationToken = default);
        Task<DataReimbursementDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<(IEnumerable<DataReimbursementDto> Items, int TotalCount)> GetAllAsync(
      Guid companyId,
      ReimbursementQueryParameters queryParams,
      CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, int deletedBy, CancellationToken cancellationToken = default);
        Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default);
        Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default);
        Task<IEnumerable<DataReimbursementDto>> GetPendingByUserAsync(int userId, CancellationToken cancellationToken = default);
        Task<int> GetStatusIdByNameAsync(string statusName, CancellationToken cancellationToken);
        Task<int> GetCurrentStatusIdAsync(int reimbursementId, CancellationToken cancellationToken);
        Task UpdateStatusAsync(int reimbursementId, int newStatusId, int approvedByUserId, CancellationToken cancellationToken);

    }


}
