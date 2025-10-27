using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Master
{
    public interface ICategoryMasterRepository
    {
        Task<int> CreateAsync(CategoryMaster entity, CancellationToken cancellationToken = default);
        Task UpdateAsync(CategoryMaster entity, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<CategoryMaster?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<CategoryMaster>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
