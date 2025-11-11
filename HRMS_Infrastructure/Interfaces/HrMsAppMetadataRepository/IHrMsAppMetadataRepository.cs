using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.HrMsAppMetadataRepository
{
    public interface IHrmsAppMetadataRepository
    {
        Task<IEnumerable<HrmsAppMetadatum>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<HrmsAppMetadatum?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task AddAsync(HrmsAppMetadatum entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(HrmsAppMetadatum entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }

}
