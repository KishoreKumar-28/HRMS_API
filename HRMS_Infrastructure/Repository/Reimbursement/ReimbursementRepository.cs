using HRMS_Domain.Context;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Reimbursement
{
    public class ReimbursementRepository : IReimbursementRepository
    {
        private readonly HRMSDbContext _context;

        public ReimbursementRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(HRMS_Domain.Models.Entity.Reimbursement reimbursement, CancellationToken cancellationToken = default)
        {
            _context.Reimbursements.Add(reimbursement);
            await _context.SaveChangesAsync(cancellationToken);
            return reimbursement.Id;
        }

        public async Task UpdateAsync(HRMS_Domain.Models.Entity.Reimbursement reimbursement, CancellationToken cancellationToken = default)
        {
            _context.Reimbursements.Update(reimbursement);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<HRMS_Domain.Models.Entity.Reimbursement?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Reimbursements
                .Include(r => r.ReimbursementNavigation)
                .Include(r => r.Employee)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        }

        public async Task<IEnumerable<  HRMS_Domain.Models.Entity.Reimbursement>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.Reimbursements
                .Where(r => r.CompanyId == companyId)
                .Include(r => r.ReimbursementNavigation)
                .ToListAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await _context.Reimbursements.FindAsync(new object[] { id }, cancellationToken);
            if (entity != null)
            {
                _context.Reimbursements.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
