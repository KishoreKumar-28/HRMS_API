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
        public async Task<List<Status>> GetActiveStatusesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Statuses
                .AsNoTracking()
                .Where(s => s.IsActive)            
                .OrderBy(s => s.StatusId)
                .ToListAsync(cancellationToken);
        }

        public async Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive == true, cancellationToken);
        }
        public async Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == action && s.IsActive==true, cancellationToken);
        }
        public async Task<bool> ExistsAsync(int statusId, CancellationToken ct = default)
        {
            return await _context.Statuses
                .AnyAsync(s => s.StatusId == statusId && s.IsActive == true, ct);
        }

       
    }
}
