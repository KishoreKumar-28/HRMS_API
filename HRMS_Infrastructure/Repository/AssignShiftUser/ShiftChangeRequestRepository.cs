using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repositories
{
    public class ShiftChangeRequestRepository : IShiftChangeRequestRepo
    {
        private readonly HRMSDbContext _context;

        public ShiftChangeRequestRepository(HRMSDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task AddAsync(ShiftChangeRequest entity, CancellationToken cancellationToken = default)
        {
            await _context.ShiftChangeRequests.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<ShiftChangeRequest?> GetByIdAsync(int requestId, CancellationToken cancellationToken = default)
        {
            return await _context.ShiftChangeRequests
                .Include(r => r.User)
                .Include(r => r.ManagerId)
                .Include(r => r.CurrentShift)
                .Include(r => r.RequestedShift)
                .FirstOrDefaultAsync(r => r.RequestId == requestId, cancellationToken);
        }

        public async Task UpdateAsync(ShiftChangeRequest entity, CancellationToken cancellationToken = default)
        {
            _context.ShiftChangeRequests.Update(entity);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<ShiftChangeRequest>> GetRequestsByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.ShiftChangeRequests
                .Where(r => r.UserId == userId)
                .Include(r => r.User)
                .Include(r => r.ManagerId)
                .Include(r => r.CurrentShift)
                .Include(r => r.RequestedShift)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<ShiftChangeRequest>> GetRequestsByManagerIdAsync(int managerId, CancellationToken cancellationToken = default)
        {
            return await _context.ShiftChangeRequests
                .Where(r => r.ManagerId == managerId && r.Status == "Pending")
                .Include(r => r.User)
                .Include(r => r.ManagerId)
                .Include(r => r.CurrentShift)
                .Include(r => r.RequestedShift)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(int assignShiftId, DateOnly shiftDate, CancellationToken cancellationToken = default)
        {
            return await _context.ShiftChangeRequests
                .AnyAsync(r => r.AssignShiftId == assignShiftId && r.ShiftDate == shiftDate, cancellationToken);
        }
    }
}
