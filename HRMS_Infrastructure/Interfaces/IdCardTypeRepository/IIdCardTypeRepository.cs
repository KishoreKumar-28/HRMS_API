using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Master
{
    public interface IIdCardTypeRepository
    {
        Task<IEnumerable<IdCardType>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<IdCardType?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<int> CreateAsync(IdCardType entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(IdCardType entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
