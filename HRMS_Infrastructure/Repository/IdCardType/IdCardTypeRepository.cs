using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Master;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repositories.Master
{
    public class IdCardTypeRepository : IIdCardTypeRepository
    {
        private readonly HRMSDbContext _context;

        public IdCardTypeRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<IdCardTypeMaster>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.IdCardTypeMasters
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IdCardTypeMaster?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.IdCardTypeMasters.FirstOrDefaultAsync(x => x.IdCardId == id, cancellationToken);
        }

        public async Task<int> CreateAsync(IdCardTypeMaster entity, CancellationToken cancellationToken = default)
        {
            await _context.IdCardTypeMasters.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.IdCardId;
        }

        public async Task UpdateAsync(IdCardTypeMaster entity, CancellationToken cancellationToken = default)
        {
            _context.IdCardTypeMasters.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var existing = await _context.IdCardTypeMasters.FirstOrDefaultAsync(x => x.IdCardId == id, cancellationToken);
            if (existing != null)
            {
                _context.IdCardTypeMasters.Remove(existing);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
