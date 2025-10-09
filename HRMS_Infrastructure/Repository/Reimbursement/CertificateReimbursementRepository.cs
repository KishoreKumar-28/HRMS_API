using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repositories.Reimbursement
{
    public class CertificateReimbursementRepository : ICertificateReimbursementRepository
    {
        private readonly HRMSDbContext _context;

        public CertificateReimbursementRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<CertificateReimbursement?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.CertificateReimbursements
                .FirstOrDefaultAsync(x => x.CertificateReimbursementId == id, cancellationToken);
        }

        public async Task<(IEnumerable<CertificateReimbursement> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            string? searchTerm,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var query = _context.CertificateReimbursements
                .Where(x => x.CompanyId == companyId);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.ToLower();
                query = query.Where(x =>
                    (x.CertificateName != null && x.CertificateName.ToLower().Contains(search)) ||
                    (x.Description != null && x.Description.ToLower().Contains(search))
                );
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.CreatedAt) // Assuming you have CreatedAt field in entity
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<int> CreateAsync(CertificateReimbursement entity, CancellationToken cancellationToken = default)
        {
            _context.CertificateReimbursements.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return entity.CertificateReimbursementId;
        }

        public async Task UpdateAsync(CertificateReimbursement entity, CancellationToken cancellationToken = default)
        {
            _context.CertificateReimbursements.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await GetByIdAsync(id, cancellationToken);
            if (entity != null)
            {
                _context.CertificateReimbursements.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<int> GetStatusIdByNameAsync(string statusAction, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == statusAction, cancellationToken);
            return status?.StatusId ?? 0;
        }

        public async Task<string> GetStatusNameByIdAsync(int statusId, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses.FindAsync(new object[] { statusId }, cancellationToken);
            return status?.StatusAction ?? "Unknown";
        }

        public async Task<List<CertificateReimbursement>> GetPendingByStatusAsync(int statusId, CancellationToken cancellationToken = default)
        {
            return await _context.CertificateReimbursements
                .Where(x => x.StatusId == statusId)
                .ToListAsync(cancellationToken);
        }

        public async Task<User?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);
        }

        public async Task<User?> GetUserByRoleAsync(string roleName, CancellationToken cancellationToken = default)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Role.RoleName == roleName, cancellationToken);
        }
    }
}
