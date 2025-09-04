using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Infrastructure.Repository.LeaveManagement
{
    public class LeaveTypeRepository : ILeaveTypeRepository
    {
        private readonly HRMSDbContext _context;

        public LeaveTypeRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public Task<bool> CreateLeaveTypeAsync(LeaveTypesDto leaveTypeDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteLeaveTypeAsync(int leaveTypeId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<LeaveTypesDto>> GetAllLeaveTypesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<LeaveTypesDto>> GetLeaveTypesAsync(int? leaveTypeId = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateLeaveTypeAsync(LeaveTypesDto leaveTypeDto)
        {
            throw new NotImplementedException();
        }
    }
}
