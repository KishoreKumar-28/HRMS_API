using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.LeaveManagement
{
    public class LeaveTypeRepository : ILeaveTypeRepository
    {
        private readonly HRMSDbContext _context;

        public LeaveTypeRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            var reason = new Reason
            {
                ReasonText = $"Created Leave Type: {leaveTypeDto.LeaveTypeName}",
                EditBy = leaveTypeDto.AddedBy
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            var leaveType = new LeaveType
            {
                LeaveTypeName = leaveTypeDto.LeaveTypeName.Trim(),
                LeaveLimit = leaveTypeDto.LeaveLimit,
                IsActive = leaveTypeDto.IsActive,
                AddedBy = leaveTypeDto.AddedBy,
                ReasonId = reason.ReasonId 
            };

            _context.LeaveTypes.Add(leaveType);
            var created = await _context.SaveChangesAsync();

            return created > 0;
        }

        public async Task<bool> DeleteLeaveTypeAsync(int leaveTypeId)
        {
            var leaveType = await _context.LeaveTypes.FindAsync(leaveTypeId);
            if (leaveType == null)
                return false;

            var reason = new Reason
            {
                ReasonText = $"Deleted Leave Type: {leaveType.LeaveTypeName}",
                EditBy = 0 // This should ideally be the user ID performing the deletion
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            // Soft delete
            leaveType.IsActive = false;
            leaveType.UpdatedAt = DateTime.UtcNow;
            leaveType.ReasonId = reason.ReasonId;

            var deleted = await _context.SaveChangesAsync();
            return deleted > 0;
        }

        public async Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync()
        {
            return await _context.LeaveTypes
                        .Select(lt => new LeaveTypeDto
                        {
                            LeaveTypeId = lt.LeaveTypeId,
                            LeaveTypeName = lt.LeaveTypeName,
                            LeaveLimit = lt.LeaveLimit,
                            IsActive = lt.IsActive,
                            AddedBy = lt.AddedBy,
                            EditedBy = lt.EditedBy,
                            CreatedAt = lt.CreatedAt,
                            UpdatedAt = lt.UpdatedAt,
                            ReasonId = lt.ReasonId
                        })
                        .ToListAsync();
        }

        public async Task<IEnumerable<LeaveTypeDto>> GetLeaveTypesAsync(int? leaveTypeId = null)
        {
            return await _context.LeaveTypes
                        .Where(lt => !leaveTypeId.HasValue || lt.LeaveTypeId == leaveTypeId.Value)
                        .Select(lt => new LeaveTypeDto
                        {
                            LeaveTypeId = lt.LeaveTypeId,
                            LeaveTypeName = lt.LeaveTypeName,
                            LeaveLimit = lt.LeaveLimit,
                            IsActive = lt.IsActive,
                            AddedBy = lt.AddedBy,
                            EditedBy = lt.EditedBy,
                            CreatedAt = lt.CreatedAt,
                            UpdatedAt = lt.UpdatedAt,
                            ReasonId = lt.ReasonId
                        })
                        .ToListAsync();
        }

        public async Task<bool> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            var leaveType = await _context.LeaveTypes.FindAsync(leaveTypeDto.LeaveTypeId);
            if (leaveType == null)
                return false;

            var reason = new Reason
            {
                ReasonText = $"Updating Leave Type: {leaveType.LeaveTypeName}",
                OldValue = JsonSerializer.Serialize(leaveType).ToString(),
                NewValue = JsonSerializer.Serialize(leaveTypeDto).ToString(),
                EditBy = 0 // This should ideally be the user ID performing the updation
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            leaveType.LeaveTypeName = leaveTypeDto.LeaveTypeName.Trim();
            leaveType.LeaveLimit = leaveTypeDto.LeaveLimit;
            leaveType.IsActive = leaveTypeDto.IsActive;
            leaveType.EditedBy = leaveTypeDto.EditedBy;
            leaveType.UpdatedAt = DateTime.UtcNow;
            leaveType.ReasonId = reason.ReasonId;

            var updated = await _context.SaveChangesAsync();
            return updated > 0;
        }
    }
}
