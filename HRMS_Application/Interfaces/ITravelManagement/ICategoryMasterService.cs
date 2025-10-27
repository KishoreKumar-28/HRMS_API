using HRMS_Domain.Models.DTOs.TravelManagement;

namespace HRMS_API.Interfaces.Master
{
    public interface ICategoryMasterService
    {
        Task<int> CreateAsync(CategoryMasterRequestDto request, int userId, CancellationToken cancellationToken = default);
        Task UpdateAsync(int id, CategoryMasterRequestDto request, int userId, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<CategoryMasterResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<CategoryMasterResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
