using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IPersonalDataService
    {
        Task<IEnumerable<PersonalDataDto>> GetPersonalDataListAsync(int? userId = null, int? personalId = null, bool? IsActive = null, CancellationToken ct = default);
        Task<bool> CreatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct = default);
        Task<bool> CreatePersonalDataAsync(PersonalDatumInDto dto, int createdBy, Guid companyId, CancellationToken ct = default);
        Task<bool> UpdatePersonalDataAsync(PersonalDatumInDto dto, CancellationToken ct = default);
        Task<bool> DeletePersonalDataAsync(int personalId, int deletedBy, string reasonText, CancellationToken ct = default);
        Task<PagedResult<PersonalDataDto>> GetPersonalDataListPagedAsync(
    string? searchText,
    int? userId,
    int? personalId,
    bool? isActive,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default);
    }
}
