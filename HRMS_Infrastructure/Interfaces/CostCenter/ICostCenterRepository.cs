using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.CostCenter
{
    public interface ICostCenterRepository
    {
        Task AddAsync(HRMS_Domain.Models.Entity.CostCenter entity, CancellationToken ct = default);
        Task UpdateAsync(HRMS_Domain.Models.Entity.CostCenter entity, CancellationToken ct = default);
        Task<HRMS_Domain.Models.Entity.CostCenter?> GetByIdAsync(long id, CancellationToken ct = default);
        Task<List<HRMS_Domain.Models.Entity.CostCenter>> GetByCompanyAsync(Guid companyId, CancellationToken ct = default);
        Task<bool> ExistsByNameAsync(Guid companyId, string name, long? excludeId = null, CancellationToken ct = default);
        Task<bool> ExistsByCodeAsync(Guid companyId, string code, long? excludeId = null, CancellationToken ct = default);
        Task SoftDeleteAsync(long costCenterId, CancellationToken ct = default);
    }
}
