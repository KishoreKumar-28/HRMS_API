using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.EmployeeBankInfoRepository
{
    public interface IEmployeeBankInfoRepository
    {
        Task AddEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<EmployeeBankInfoGetDto>> GetEmployeeBankInfos(int userId, int? bankInfoId = null, CancellationToken cancellationToken = default);
        Task DeleteEmployeeBankInfo(int bankInfoId, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeBankStatus(int bankInfoId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<EmployeeBankInfo>> GetEmployeeBanksByStatus(int? bankIndoId, int statusId, int userId, CancellationToken cancellationToken = default);
    }
}
