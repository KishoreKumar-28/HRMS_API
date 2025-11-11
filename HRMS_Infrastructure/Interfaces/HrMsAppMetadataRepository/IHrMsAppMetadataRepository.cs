using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.HrMsAppMetadataRepository
{
    public interface IHrMsAppMetadataRepository
    {
        Task<IEnumerable<HrmsAppMetadatum>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<HrmsAppMetadatum?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(HrmsAppMetadatum entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(HrmsAppMetadatum entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }

}
