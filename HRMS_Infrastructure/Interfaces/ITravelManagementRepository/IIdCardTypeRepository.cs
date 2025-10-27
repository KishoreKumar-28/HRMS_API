using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Master
{
    public interface IIdCardTypeRepository
    {
        Task<IEnumerable<IdCardTypeMaster>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IdCardTypeMaster?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(IdCardTypeMaster entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(IdCardTypeMaster entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
