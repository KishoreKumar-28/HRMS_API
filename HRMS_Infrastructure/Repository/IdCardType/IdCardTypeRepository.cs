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

        public async Task<IEnumerable<IdCardType>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.IdCardTypes
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IdCardType?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.IdCardTypes.FirstOrDefaultAsync(x => x.IdCardId == id, cancellationToken);
        }

        public async Task<int> CreateAsync(IdCardType entity, CancellationToken cancellationToken = default)
        {
            await _context.IdCardTypes.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.IdCardId;
        }

        public async Task UpdateAsync(IdCardType entity, CancellationToken cancellationToken = default)
        {
            _context.IdCardTypes.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var existing = await _context.IdCardTypes.FirstOrDefaultAsync(x => x.IdCardId == id, cancellationToken);
            if (existing != null)
            {
                _context.IdCardTypes.Remove(existing);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
