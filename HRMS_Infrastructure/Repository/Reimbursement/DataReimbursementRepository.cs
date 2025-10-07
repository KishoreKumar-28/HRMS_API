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
    public class DataReimbursementRepository : IDataReimbursementRepository
    {
        private readonly HRMSDbContext _context;

        public DataReimbursementRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<DataReimbursement?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            await _context.DataReimbursements.FirstOrDefaultAsync(x => x.DataReimbursementId == id, cancellationToken);

        public async Task<IEnumerable<DataReimbursement>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default) =>
            await _context.DataReimbursements.Where(x => x.CompanyId == companyId).ToListAsync(cancellationToken);

        public async Task<int> CreateAsync(DataReimbursement entity, CancellationToken cancellationToken = default)
        {
            await _context.DataReimbursements.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.DataReimbursementId;
        }

        public async Task UpdateAsync(DataReimbursement entity, CancellationToken cancellationToken = default)
        {
            _context.DataReimbursements.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.DataReimbursements.Remove(entity);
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

        public async Task<List<DataReimbursement>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default) =>
            await _context.DataReimbursements.Where(r => r.StatusId == statusId).ToListAsync(cancellationToken);

        public async Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default) =>
            await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);

        public async Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Role != null && u.Role.RoleName == roleName && (u.IsActive ?? false), cancellationToken);

        }
    }
}
