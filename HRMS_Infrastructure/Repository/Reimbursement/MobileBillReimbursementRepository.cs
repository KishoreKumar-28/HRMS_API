using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repositories.Reimbursement
{
    public class MobileBillReimbursementRepository : IMobileBillReimbursementRepository
    {
        private readonly HRMSDbContext _context;

        public MobileBillReimbursementRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<MobileBillReimbursement?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            await _context.MobileBillReimbursements.FirstOrDefaultAsync(x => x.MobileBillReimbursementId == id, cancellationToken);

        public async Task<IEnumerable<MobileBillReimbursement>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default) =>
            await _context.MobileBillReimbursements.Where(x => x.CompanyId == companyId).ToListAsync(cancellationToken);

        public async Task<int> CreateAsync(MobileBillReimbursement entity, CancellationToken cancellationToken = default)
        {
            await _context.MobileBillReimbursements.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.MobileBillReimbursementId;
        }

        public async Task UpdateAsync(MobileBillReimbursement entity, CancellationToken cancellationToken = default)
        {
            _context.MobileBillReimbursements.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.MobileBillReimbursements.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<int> GetStatusIdByNameAsync(string statusAction, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == statusAction && s.IsActive, cancellationToken);
            if (status == null) throw new KeyNotFoundException($"Status '{statusAction}' not found.");
            return status.StatusId;
        }

        public async Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive, cancellationToken);
            if (status == null) throw new KeyNotFoundException($"Status with ID '{statusId}' not found.");
            return status.StatusAction;
        }

        public async Task<List<MobileBillReimbursement>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default) =>
            await _context.MobileBillReimbursements.Where(r => r.StatusId == statusId).ToListAsync(cancellationToken);

        // Get a user by ID (to check ReportingTo)
        public async Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default) =>
            await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        // Get a user by role (HR manager, Finance manager)
        public async Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Role != null && u.Role.RoleName == roleName && u.IsActive == true, cancellationToken);
        }
    }
}
