using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.LeaveManagement
{
    public class LeaveEntitlementRepository : ILeaveEntitlementRepository
    {
        private readonly HRMSDbContext _context;

        public LeaveEntitlementRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public Task<LeaveEntitlementDto> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteLeaveEntitlementAsync(int leaveEntitlementId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(int id, int? empId = null, int? empTypeId = null, int? leaveTypeId = null)
        {
            var query = _context.LeaveEntitlements
            .AsQueryable();

            // Required filter
            query = query.Where(le => le.LeaveEntitlementId == id);

            // Optional filters
            if (empId.HasValue)
                query = query.Where(le => le.EmpId == empId.Value);

            if (empTypeId.HasValue)
                query = query.Where(le => le.EmpTypeId == empTypeId.Value);

            if (leaveTypeId.HasValue)
                query = query.Where(le => le.LeaveTypeId == leaveTypeId.Value);

            return await query.Select(le => new LeaveEntitlementDto
            {
                LeaveEntitlementId = le.LeaveEntitlementId,
                EmpId = le.EmpId,
                LeaveTypeId = le.LeaveTypeId,
                EmpTypeId = le.EmpTypeId,
                Year = le.Year,
                TotalAllocated = le.TotalAllocated,
                TotalUsed = le.TotalUsed,
                CreatedBy = le.CreatedBy,
                EditedBy = le.EditedBy,
                CreatedAt = le.CreatedAt,
                UpdatedAt = le.UpdatedAt,
                ReasonId = le.ReasonId
            }).ToListAsync();
        }

        public Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            throw new NotImplementedException();
        }
    }
}
