using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserManagement.EmployeeBankInfoRepository
{
    public interface IEmployeeBankInfoRepository
    {
        Task<EmployeeBankInfo?> GetByIdAsync(int bankInfoId, CancellationToken ct = default);       
        Task AddAsync(EmployeeBankInfo entity, CancellationToken ct = default);
        Task UpdateAsync(EmployeeBankInfo entity, CancellationToken ct = default);

        Task<Status?> GetStatusByActionAsync(string action, CancellationToken ct = default);

        Task<Status?> GetStatusByIdAsync(int statusId, CancellationToken ct = default);

        Task<(IEnumerable<EmployeeBankInfo> Items, int TotalCount)> GetEmployeeBankByUserAsync(
            int userId,
            int? bankInfoId = null,
            int? targetUserId = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null,
            Guid? companyId = null,
            short? branchId = null,
            CancellationToken ct = default);

        Task<bool> EmployeeBankInfoExistsAsync(
            int userId,
            string bankAccountName,
            string bankAccountNo,
            string ifsccode,
            CancellationToken ct);
    }
}
