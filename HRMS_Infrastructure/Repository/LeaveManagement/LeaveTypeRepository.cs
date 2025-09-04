using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;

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
            var leaveType = new LeaveType
            {
                LeaveTypeName = leaveTypeDto.LeaveTypeName,
                LeaveLimit = leaveTypeDto.LeaveLimit,
                IsActive = leaveTypeDto.IsActive,
                AddedBy = leaveTypeDto.AddedBy,
                ReasonId = leaveTypeDto.ReasonId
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

            // Soft delete
            leaveType.IsActive = false;
            leaveType.UpdatedAt = DateTime.UtcNow;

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


            leaveType.LeaveTypeName = leaveTypeDto.LeaveTypeName;
            leaveType.LeaveLimit = leaveTypeDto.LeaveLimit;
            leaveType.IsActive = leaveTypeDto.IsActive;
            leaveType.EditedBy = leaveTypeDto.EditedBy;
            leaveType.UpdatedAt = DateTime.UtcNow;
            leaveType.ReasonId = leaveTypeDto.ReasonId;

            var updated = await _context.SaveChangesAsync();
            return updated > 0;
        }
    }
}
