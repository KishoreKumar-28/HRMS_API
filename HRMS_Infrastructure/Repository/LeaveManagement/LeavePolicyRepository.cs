using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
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

        public Task<LeavePolicy> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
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

        public Task<LeavePolicyDto> GetLeavePolicyAsync(int? empTypeId, int? leaveTypeId)
        {
            throw new NotImplementedException();
        }

        public Task<LeavePolicyDto> GetLeavePolicyByIdAsync(int leavePolicyId)
        {
            throw new NotImplementedException();
        }

        public Task<LeavePolicy> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            throw new NotImplementedException();
        }
    }
}
