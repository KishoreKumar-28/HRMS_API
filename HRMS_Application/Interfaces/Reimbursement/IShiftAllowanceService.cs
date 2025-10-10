using HRMS_Domain.Models.DTOs.Reimbursement;

public interface IShiftAllowanceService
{
    Task<int> CreateAsync(ShiftAllowanceDto dto, int userId, Guid companyId, short branchId, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, ShiftAllowanceDto dto, int userId, CancellationToken cancellationToken = default);
    Task<ShiftAllowanceDto?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default);
    Task<(IEnumerable<ShiftAllowanceDto> Items, int TotalCount)> GetAllAsync(
        Guid companyId,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, Guid companyId, int userId, CancellationToken cancellationToken = default);
    Task ApproveAsync(int id, int approverId, CancellationToken cancellationToken = default);
    Task RejectAsync(int id, int approverId, CancellationToken cancellationToken = default);
    Task<IEnumerable<ShiftAllowanceDto>> GetPendingReimbursementsAsync(int userId, CancellationToken cancellationToken = default);
    Task<int> GetStatusIdByNameAsync(string statusName, CancellationToken cancellationToken);
    Task<int> GetCurrentStatusIdAsync(int reimbursementId, CancellationToken cancellationToken);
    Task UpdateStatusAsync(int reimbursementId, int newStatusId, int approvedByUserId, CancellationToken cancellationToken);
}
