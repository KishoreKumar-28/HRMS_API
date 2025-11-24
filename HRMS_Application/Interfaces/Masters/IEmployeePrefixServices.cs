using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.Masters
{
    public interface IEmployeePrefixServices
    {
        Task<bool> CreatePrefixAsync(EmployeePrefixInDto dto, CancellationToken ct);
        Task<bool> DeletePrefixAsync(int prefixId, string? reason, CancellationToken ct);
        Task<EmployeePrefixMaster?> GetPrefixByIdAsync(int prefixId, CancellationToken ct = default);
        Task<IEnumerable<EmployeePrefixLoadDto>> GetPrefixesAsync(Guid? companyId = null, int? empTypeId = null, bool? isActive = true, string? sortOrder = "asc", CancellationToken ct = default);
        Task<bool> UpdatePrefixAsync(EmployeePrefixInDto dto, CancellationToken ct);
        Task<PagedResult<EmployeePrefixLoadDto>> GetPrefixesPagedAsync(
   string? searchText,
      Guid? companyId = null,
       int? empTypeId = null,
       bool? isActive = true,
  int? pageNo = null,
   int? pageSize = null,
   CancellationToken ct = default);
        Task<bool> ExistsPrefixAsync(string prefix, CancellationToken ct = default);
    }

}