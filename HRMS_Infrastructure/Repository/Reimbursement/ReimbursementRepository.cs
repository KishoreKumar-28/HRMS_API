using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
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

        // Query method to get reimbursements
        public Task<IQueryable<HRMS_Domain.Models.Entity.Reimbursement>> QueryAsync(CancellationToken ct)
        {
            return Task.FromResult(
                _context.Reimbursements
                    .Include(r => r.ReimbursementNavigation)
                    .Include(r => r.Employee)
                    .AsQueryable()
            );
        }

        // Method to validate the reimbursement amount against the allowed limit
        public async Task<bool> ValidateReimbursementAmountAsync(int reimbursementId, decimal amount, CancellationToken cancellationToken = default)
        {
            var reimbursementMaster = await _context.ReimbursementMasters
                .Where(rm => rm.ReimbursementId == reimbursementId)
                .FirstOrDefaultAsync(cancellationToken);

            if (reimbursementMaster == null)
            {
                throw new InvalidOperationException("Reimbursement type not found in master list.");
            }

            // Check if the amount is within the allowed limit
            return amount <= reimbursementMaster.Amount;
        }

        // Create a reimbursement entry after validating the amount
        public async Task<int> CreateAsync(HRMS_Domain.Models.Entity.Reimbursement reimbursement, CancellationToken cancellationToken = default)
        {
            // Validate amount against the allowed amount in ReimbursementMaster
            bool isAmountValid = await ValidateReimbursementAmountAsync(reimbursement.ReimbursementId, reimbursement.Amount, cancellationToken);
            if (!isAmountValid)
            {
                throw new InvalidOperationException("The reimbursement amount exceeds the allowed limit.");
            }

            _context.Reimbursements.Add(reimbursement);
            await _context.SaveChangesAsync(cancellationToken);
            return reimbursement.Id;
        }

        // Update a reimbursement
        public async Task UpdateAsync(HRMS_Domain.Models.Entity.Reimbursement reimbursement, CancellationToken cancellationToken = default)
        {
            _context.Reimbursements.Update(reimbursement);
            await _context.SaveChangesAsync(cancellationToken);
        }

        // Get a reimbursement by its ID
        public async Task<HRMS_Domain.Models.Entity.Reimbursement?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Reimbursements
                .Include(r => r.ReimbursementNavigation)
                .Include(r => r.Employee)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        }

        // Get all reimbursements for a company
        public async Task<IEnumerable<HRMS_Domain.Models.Entity.Reimbursement>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.Reimbursements
                .Where(r => r.CompanyId == companyId)
                .Include(r => r.ReimbursementNavigation)
                .ToListAsync(cancellationToken);
        }

        // Delete a reimbursement entry by its ID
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
