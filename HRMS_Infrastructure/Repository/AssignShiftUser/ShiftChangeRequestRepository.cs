using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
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
                .Include(r => r.CurrentShift)
                .Include(r => r.RequestedShift)
                .ToListAsync(cancellationToken);
        }

        public async Task<(IReadOnlyList<ShiftChangeRequest> Items, int TotalCount)>
            GetRequestsByManagerIdPagedAsync(
                int managerId,
                ShiftChangePendingFilterDto req,
                CancellationToken cancellationToken)
        {
            var query = _context.ShiftChangeRequests
                .AsNoTracking()
                .Include(r => r.User)
                .Include(r => r.CurrentShift)
                .Include(r => r.RequestedShift)
                .Where(r => r.ManagerId == managerId && r.Status == "Pending");

            if (!string.IsNullOrWhiteSpace(req.Search))
            {
                var search = req.Search.ToLower();
                query = query.Where(r =>
                    r.User != null &&
                    (
                        r.User.UserName.ToLower().Contains(search) ||
                        r.User.EmployeeCode.ToLower().Contains(search)
                    ));
            }

            if (req.FromDate.HasValue)
                query = query.Where(r => r.ShiftDate >= req.FromDate.Value);

            if (req.ToDate.HasValue)
                query = query.Where(r => r.ShiftDate <= req.ToDate.Value);

            if (req.UserId.HasValue)
                query = query.Where(r => r.UserId == req.UserId.Value);

            if (req.CurrentShiftId.HasValue)
                query = query.Where(r => r.CurrentShiftId == req.CurrentShiftId.Value);

            if (req.RequestedShiftId.HasValue)
                query = query.Where(r => r.RequestedShiftId == req.RequestedShiftId.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(r => r.CreatedAt)   
                .Skip((req.Page - 1) * req.PageSize)
                .Take(req.PageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<bool> ExistsAsync(DateOnly shiftDate, CancellationToken cancellationToken = default)
        {
            return await _context.ShiftChangeRequests
                .AnyAsync(r => r.ShiftDate == shiftDate && r.Status == "Pending", cancellationToken);
        }

        #region New Method to Update AssignShift after Approval

        /// <summary>
        /// Update the AssignShift record after a shift change request has been approved.
        /// </summary>
        public async Task UpdateAssignShiftAsync(int requestId, int currentUserId, CancellationToken cancellationToken = default)
        {
            var request = await _context.ShiftChangeRequests
                .Include(r => r.User)
                .Include(r => r.CurrentShift)
                .Include(r => r.RequestedShift)
                .FirstOrDefaultAsync(r => r.RequestId == requestId, cancellationToken);

            if (request == null)
            {
                throw new KeyNotFoundException("Shift change request not found.");
            }

            var assignShift = await _context.AssignShifts
                .FirstOrDefaultAsync(a => a.UserId == request.UserId && a.ShiftDate == request.ShiftDate, cancellationToken);

            if (assignShift != null)
            {
                assignShift.IsActive = false;
                assignShift.EditedBy = currentUserId;
                assignShift.EditedAt = DateTime.UtcNow;
                _context.AssignShifts.Update(assignShift);
                await _context.SaveChangesAsync(cancellationToken);

                var assignShiftDto = new AssignShiftAuditDto
                {
                    AssignShiftId = assignShift.AssignShiftId,
                    UserId = assignShift.UserId,
                    ShiftDate = assignShift.ShiftDate,
                    IsActive = assignShift.IsActive,
                    ShiftName = assignShift.Shift?.ShiftName, 
                    EmployeeCode = assignShift.User?.EmployeeCode 
                };

                var deactivateAudit = new AuditLog
                {
                    TableName = "AssignShift",
                    RecordId = assignShift.AssignShiftId.ToString(),
                    OldValue = JsonSerializer.Serialize(assignShiftDto),
                    NewValue = JsonSerializer.Serialize(new { assignShift.IsActive }),
                    AuditInfo = $"Shift deactivated for {assignShift.ShiftDate:yyyy-MM-dd}",
                    EditBy = currentUserId,
                    EditedAt = DateTime.UtcNow
                };
                await _context.AuditLogs.AddAsync(deactivateAudit, cancellationToken);
            }

            // Create a new shift assignment (requested shift)
            var newAssignShift = new AssignShift
            {
                UserId = request.UserId,
                ShiftId = request.RequestedShiftId, // New shift after approval
                ShiftDate = request.ShiftDate,
                IsActive = true,
                CreatedBy = currentUserId,
                CreatedAt = DateTime.UtcNow,
                CompanyId = request.CompanyId,  // Assuming CompanyId is part of the request
                BranchId = (short)request.BranchId  // Assuming BranchId is part of the request
            };

            _context.AssignShifts.Add(newAssignShift);
            await _context.SaveChangesAsync(cancellationToken);

            // Create DTO for the new shift assignment
            var newAssignShiftDto = new AssignShiftAuditDto
            {
                AssignShiftId = newAssignShift.AssignShiftId,
                UserId = newAssignShift.UserId,
                ShiftDate = newAssignShift.ShiftDate,
                IsActive = newAssignShift.IsActive,
                ShiftName = newAssignShift.Shift?.ShiftName,  // Assuming Shift is included in the query
                EmployeeCode = newAssignShift.User?.EmployeeCode // Assuming User is included in the query
            };

            // Add an audit log for the new shift assignment
            var activateAudit = new AuditLog
            {
                TableName = "AssignShift",
                RecordId = newAssignShift.AssignShiftId.ToString(),
                OldValue = null,
                NewValue = JsonSerializer.Serialize(newAssignShiftDto),
                AuditInfo = $"Shift reassigned on {newAssignShift.ShiftDate:yyyy-MM-dd} (Approved Change)",
                EditBy = currentUserId,
                EditedAt = DateTime.UtcNow
            };
            await _context.AuditLogs.AddAsync(activateAudit, cancellationToken);

            // Save the audit log
            await _context.SaveChangesAsync(cancellationToken);
        }

        #endregion
    }
}
