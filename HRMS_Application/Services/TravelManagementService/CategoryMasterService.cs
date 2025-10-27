using HRMS_API.Interfaces.Master;
using HRMS_Domain.Models.DTOs.TravelManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Master;

namespace HRMS_API.Services.Master
{
    public class CategoryMasterService : ICategoryMasterService
    {
        private readonly ICategoryMasterRepository _repository;

        public CategoryMasterService(ICategoryMasterRepository repository)
        {
            _repository = repository;
        }

        public async Task<int> CreateAsync(CategoryMasterRequestDto request, int userId, CancellationToken cancellationToken = default)
        {
            var entity = new CategoryMaster
            {
                CategoryName = request.CategoryName,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            return await _repository.CreateAsync(entity, cancellationToken);
        }

        public async Task UpdateAsync(int id, CategoryMasterRequestDto request, int userId, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken)
                         ?? throw new KeyNotFoundException("Category not found");

            entity.CategoryName = request.CategoryName;
            entity.UpdatedBy = userId;
            entity.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(entity, cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            await _repository.DeleteAsync(id, cancellationToken);
        }

        public async Task<CategoryMasterResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _repository.GetByIdAsync(id, cancellationToken);
            if (entity == null) return null;

            return new CategoryMasterResponseDto
            {
                CategoryId = entity.CategoryId,
                CategoryName = entity.CategoryName,
                CreatedBy = entity.CreatedBy,
                CreatedAt = entity.CreatedAt,
                UpdatedBy = entity.UpdatedBy,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public async Task<IEnumerable<CategoryMasterResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _repository.GetAllAsync(cancellationToken);
            return entities.Select(x => new CategoryMasterResponseDto
            {
                CategoryId = x.CategoryId,
                CategoryName = x.CategoryName,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,
                UpdatedBy = x.UpdatedBy,
                UpdatedAt = x.UpdatedAt
            });
        }
    }
}
