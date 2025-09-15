using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Infrastructure.Repository.LeaveManagement
{
    public class LeavePolicyRepository : ILeavePolicyRepository
    {
        private readonly HRMSDbContext _context;

        public LeavePolicyRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteLeavePolicyAsync(int leavePolicyId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync()
        {
            throw new NotImplementedException();
        }

        public Task<LeavePolicyDto> GetLeavePolicyAsync(int leavePolicyId)
        {
            throw new NotImplementedException();
        }

        public Task<LeavePolicyDto> GetLeavePolicyByEmpTypeIdAsync(int empTypeId)
        {
            throw new NotImplementedException();
        }

        public Task<LeavePolicyDto> GetLeavePolicyByLeaveTypeIdAsync(int leaveTypeId)
        {
            throw new NotImplementedException();
        }

        public Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            throw new NotImplementedException();
        }
    }
}
