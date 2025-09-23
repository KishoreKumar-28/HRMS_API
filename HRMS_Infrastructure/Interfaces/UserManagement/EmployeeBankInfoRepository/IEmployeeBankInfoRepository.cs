using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserManagement.EmployeeBankInfoRepository
{
    public interface IEmployeeBankInfoRepository
    {
        Task<EmployeeBankInfo?> GetByIdAsync(int bankInfoId, CancellationToken ct = default);
        Task<(IEnumerable<EmployeeBankInfo> Items, int TotalCount)> GetByUserAsync(int userId, int? bankInfoId, int pageNumber, int pageSize, CancellationToken ct = default);
        Task<IEnumerable<EmployeeBankInfo>> GetByStatusAsync(int statusId, int? bankInfoId = null, int? userId = null, CancellationToken ct = default);
        Task AddAsync(EmployeeBankInfo entity, CancellationToken ct = default);
        Task UpdateAsync(EmployeeBankInfo entity, CancellationToken ct = default);

        Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default);
    }
}
