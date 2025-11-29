using HRMS_Domain.Models.DTOs.CostCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.CostCenter
{
    public interface ICostCenterService
    {
        Task AddAsync(CostCenterDto dto, int userId, CancellationToken ct);
        Task UpdateAsync(CostCenterDto dto, int userId, CancellationToken ct);
        Task<List<CostCenterGetDto>> GetByCompanyAsync(Guid companyId, CancellationToken ct);
        Task SoftDeleteAsync(long costCenterId, int userId, CancellationToken ct = default);
    }
}
