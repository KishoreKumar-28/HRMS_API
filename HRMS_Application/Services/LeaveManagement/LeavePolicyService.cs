using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeavePolicyService : ILeavePolicyService
    {
        private readonly ILeavePolicyRepository _repository;
        private readonly HRMSDbContext _context;
        public LeavePolicyService(ILeavePolicyRepository repository, HRMSDbContext context)
        {
            _repository = repository;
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
