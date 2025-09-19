using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement.EmployeeBankInfoService
{
    public interface IEmployeeBankInfoService
    {
        Task AddEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken cancellationToken = default);
        Task<PagedResult<EmployeeBankInfoGetDto>>GetEmployeeBankInfosAsync(int userId, int? bankInfoId, int pageNumber, int pageSize, CancellationToken ct = default);
        Task DeleteEmployeeBankInfo(int bankInfoId, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeBankStatus(int bankInfoId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<EmployeeBankInfo>> GetEmployeeBanksByStatus(int? bankIndoId, int statusId, int userId, CancellationToken cancellationToken = default);
    }
}
