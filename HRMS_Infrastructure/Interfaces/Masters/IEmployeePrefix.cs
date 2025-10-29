using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Masters
{
    public interface IEmployeePrefix
    {
        Task<int> CreatePrefixAsync(EmployeePrefixMaster entity, CancellationToken ct = default);
        Task DeletePrefixAsync(int prefixId, int logUserId, CancellationToken ct = default);
        Task<bool> ExcludePrefixExistAsync(string Prefix, int prefixId, CancellationToken ct = default);
        Task<bool> ExistsPrefixAsync(string prefix, CancellationToken ct = default);
        Task<EmployeePrefixMaster?> GetPrefixByIdAsync(int prefixId, CancellationToken ct = default);
        Task<IEnumerable<EmployeePrefixLoadDto>> GetPrefixesAsync(Guid? companyId = null, int? empTypeId = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
    
        IQueryable<EmployeePrefixMaster> GetPrefixesQueryable(string? searchText, Guid? companyId = null, int? empTypeId = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        Task<bool> IsEmployeePrefixInUseAsync(string prefix, CancellationToken ct = default);
        Task UpdatePrefixAsync(EmployeePrefixMaster entity, CancellationToken ct = default);
        Task UpdateSequenceAsync(Guid companyId, int empTypeId, int sequence, int loggedUser, CancellationToken ct = default);
    }
}