using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Reimbursement
{
    public interface IMobileBillReimbursementRepository
    {
        Task<MobileBillReimbursement?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<MobileBillReimbursement>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(MobileBillReimbursement entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(MobileBillReimbursement entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<int> GetStatusIdByNameAsync(string statusAction, CancellationToken cancellationToken = default);
        Task<List<MobileBillReimbursement>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default);
        Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default);

    }
}
