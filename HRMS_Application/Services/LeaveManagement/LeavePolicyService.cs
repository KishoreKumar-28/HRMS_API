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

        public async Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            // Validation: Validate employee type and leave type exist in the system
            var empTypeExists = await _context.EmployeeTypes.FindAsync(leavePolicyDto.EmpTypeId);
            if (empTypeExists == null)
            {
                throw new KeyNotFoundException("The specified employee type does not exist.");
            }
            
            var leaveTypeExists = await _context.LeaveTypes.FindAsync(leavePolicyDto.LeaveTypeId);
            if (leaveTypeExists == null)
            {
                throw new KeyNotFoundException("The specified leave type does not exist.");
            }

            // Validation: Check if a leave policy already exists for the given employee type and leave type
            var existingPolicy = await _repository.GetLeavePolicyAsync(leavePolicyDto.EmpTypeId, leavePolicyDto.LeaveTypeId);
            if (existingPolicy != null && existingPolicy.Any())
            {
                throw new InvalidOperationException("A leave policy already exists for the given employee type and leave type.");
            }

            var createdEntity = await _repository.CreateLeavePolicyAsync(leavePolicyDto);

            return createdEntity;
        }

        public async Task<bool> DeleteLeavePolicyAsync(long leavePolicyId, int deletedBy)
        {
            // TODO: Allow delete only if leave policy is not in use
            return await _repository.DeleteLeavePolicyAsync(leavePolicyId, deletedBy);
        }

        public async Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync()
        {
            var leavePolicies =  await _repository.GetAllLeavePolicyAsync();
            leavePolicies = leavePolicies.OrderByDescending(x => x.CreatedAt);

            return leavePolicies;
        }

        public async Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(int? empTypeId = null, int? leaveTypeId = null)
        {
            var leavePolicies = await _repository.GetLeavePolicyAsync(empTypeId, leaveTypeId);
            leavePolicies = leavePolicies.OrderByDescending(x => x.CreatedAt);

            return leavePolicies;
        }

        public async Task<LeavePolicyDto> GetLeavePolicyByIdAsync(long leavePolicyId)
        {
            return await _repository.GetLeavePolicyByIdAsync(leavePolicyId);
        }

        public async Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            // Validation: Validate employee type and leave type exist in the system
            var empTypeExists = await _context.EmployeeTypes.FindAsync(leavePolicyDto.EmpTypeId);
            if (empTypeExists == null)
            {
                throw new KeyNotFoundException("The specified employee type does not exist.");
            }

            var leaveTypeExists = await _context.LeaveTypes.FindAsync(leavePolicyDto.LeaveTypeId);
            if (leaveTypeExists == null)
            {
                throw new KeyNotFoundException("The specified leave type does not exist.");
            }

            var updatedEntity = await _repository.UpdateLeavePolicyAsync(leavePolicyDto);

            return updatedEntity;
        }
    }
}
