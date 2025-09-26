using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repositories
{
    public class ReimbursementApprovalRepository : IReimbursementApprovalRepository
    {
       private readonly HRMSDbContext _context;

        public ReimbursementApprovalRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<ReimbursementApproval> GetByIdAsync(int id)
        {
            return await _context.ReimbursementApprovals
                .Include(r => r.Employee)
                .Include(r => r.Role)
                .Include(r => r.ApprovedByNavigation)
                .FirstOrDefaultAsync(r => r.ReimbursementApprovalId == id);
        }

        public async Task<IEnumerable<ReimbursementApproval>> GetAllAsync()
        {
            return await _context.ReimbursementApprovals
                .Include(r => r.Employee)
                .Include(r => r.Role)
                .ToListAsync();
        }

        public async Task AddAsync(ReimbursementApproval approval)
        {
            await _context.ReimbursementApprovals.AddAsync(approval);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ReimbursementApproval approval)
        {
            _context.ReimbursementApprovals.Update(approval);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _context.ReimbursementApprovals.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ReimbursementApproval>> GetByStatusAsync(string status)
        {
            return await _context.ReimbursementApprovals
                .Where(r => r.Status == status)
                .ToListAsync();
        }

        public async Task<IEnumerable<ReimbursementApproval>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _context.ReimbursementApprovals
                .Where(r => r.EmployeeId == employeeId)
                .ToListAsync();
        }
    }
}
