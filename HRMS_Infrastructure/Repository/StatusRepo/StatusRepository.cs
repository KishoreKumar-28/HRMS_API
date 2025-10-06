using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;

using HRMS_Infrastructure.Interfaces.StatusRepo;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.StatusRepo
{
    public class StatusRepository : IStatusRepository
    {
        private readonly HRMSDbContext _context;

        public StatusRepository(HRMSDbContext context)
        {
            _context = context;
        }
        public async Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId, cancellationToken);
        }
        public async Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == action, cancellationToken);
        }
        public async Task<bool> ExistsAsync(int statusId, CancellationToken ct = default)
        {
            return await _context.Statuses
                .AnyAsync(s => s.StatusId == statusId, ct);
        }

        public async Task<List<PendingApprovalDto>> GetAllPendingApprovalsAsync(CancellationToken ct = default)
        {
            /* Throwing Error so commented on 03/10/2025
            return  await _context.PendingApprovals
     .FromSqlRaw("SELECT * FROM fn_get_all_pending_approvals()")
     .ToListAsync(ct);
         */
            return new();
        }
    }
}
