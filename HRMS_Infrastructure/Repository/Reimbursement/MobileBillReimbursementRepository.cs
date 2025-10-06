using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;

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

        // **New method to get StatusName by Id**
        public async Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive, cancellationToken);
            if (status == null) throw new KeyNotFoundException($"Status with ID '{statusId}' not found.");
            return status.StatusAction;
        }

        public async Task<List<MobileBillReimbursement>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default) =>
            await _context.MobileBillReimbursements.Where(r => r.StatusId == statusId).ToListAsync(cancellationToken);
    }
}
