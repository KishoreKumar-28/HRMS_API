using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.HrMsAppMetadataRepository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repositories.Metadata
{
    public class HrMsAppMetadataRepository : IHrMsAppMetadataRepository
    {
        private readonly HRMSDbContext _context;

        public HrMsAppMetadataRepository(HRMSDbContext context)
        {
            _context = context;
        }

        //public async Task<IEnumerable<HrMsAppMetadatum>> GetAllAsync(CancellationToken cancellationToken = default)
        //{
        //    //return await _context.HrMsAppMetadata
        //    //    .OrderByDescending(x => x.Createdat)
        //    //    .ToListAsync(cancellationToken);
        //}

        //public async Task<HrMsAppMetadatum?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        //{
        //    //return await _context.HrMsAppMetadata
        //        .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        //}

        //public async Task AddAsync(HrMsAppMetadatum entity, CancellationToken cancellationToken = default)
        //{
        //   // await _context.HrMsAppMetadata.AddAsync(entity, cancellationToken);
        //    await _context.SaveChangesAsync(cancellationToken);
        //}

        //public async Task UpdateAsync(HrMsAppMetadatum entity, CancellationToken cancellationToken = default)
        //{
        //   // _context.HrMsAppMetadata.Update(entity);
        //    await _context.SaveChangesAsync(cancellationToken);
        //}

        //public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        //{
        //    var existing = await GetByIdAsync(id, cancellationToken);
        //    if (existing != null)
        //    {
        //        _context.HrMsAppMetadata.Remove(existing);
        //        await _context.SaveChangesAsync(cancellationToken);
        //    }
        //}
    }
}
