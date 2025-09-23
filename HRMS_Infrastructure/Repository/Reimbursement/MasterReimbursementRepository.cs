using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Reimbursement
{
    public class MasterReimbursementRepository : IMasterReimbursementRepo
    {
        private readonly HRMSDbContext _context;

        public MasterReimbursementRepository(HRMSDbContext context)
        {
            _context = context;
        }

        // Add a new ReimbursementMaster
        public async Task<int> AddAsync(ReimbursementMaster entity, CancellationToken cancellationToken = default)
        {
            await _context.ReimbursementMasters.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.ReimbursementId;
        }

        // Soft delete ReimbursementMaster
        public async Task DeleteAsync(ReimbursementMaster entity, CancellationToken cancellationToken = default)
        {
            _context.ReimbursementMasters.Update(entity); 
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Get All by CompanyId
        public async Task<IEnumerable<ReimbursementMaster>> GetAllByCompanyAsync(Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.ReimbursementMasters
                .Where(r => r.CompanyId == companyId && r.IsActive)
                .ToListAsync(cancellationToken);
        }

        // Get by Id and CompanyId
        public async Task<ReimbursementMaster?> GetByIdAsync(int id, Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.ReimbursementMasters
                .Where(r => r.ReimbursementId == id && r.CompanyId == companyId && r.IsActive)
                .FirstOrDefaultAsync(cancellationToken);
        }

        // Update ReimbursementMaster
        public async Task UpdateAsync(ReimbursementMaster entity, CancellationToken cancellationToken = default)
        {
            _context.ReimbursementMasters.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
