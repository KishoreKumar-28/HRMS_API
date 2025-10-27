using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Master;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repositories.Master
{
    public class CategoryMasterRepository : ICategoryMasterRepository
    {
        private readonly HRMSDbContext _context;

        public CategoryMasterRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(CategoryMaster entity, CancellationToken cancellationToken = default)
        {
            _context.CategoryMasters.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.CategoryId;
        }

        public async Task UpdateAsync(CategoryMaster entity, CancellationToken cancellationToken = default)
        {
            _context.CategoryMasters.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _context.CategoryMasters.FindAsync(new object?[] { id }, cancellationToken);
            if (entity != null)
            {
                _context.CategoryMasters.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<CategoryMaster?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.CategoryMasters.FirstOrDefaultAsync(x => x.CategoryId == id, cancellationToken);
        }

        public async Task<IEnumerable<CategoryMaster>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.CategoryMasters.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
        }
    }
}
