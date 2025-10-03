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
            var createdEntity = await _repository.CreateLeavePolicyAsync(leavePolicyDto);

            return createdEntity;
        }

        public async Task<bool> DeleteLeavePolicyAsync(int leavePolicyId, int deletedBy)
        {
            // TODO: Allow delete only if leave policy is not in use
            return await _repository.DeleteLeavePolicyAsync(leavePolicyId, deletedBy);
        }

        public async Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync()
        {
            return await _repository.GetAllLeavePolicyAsync();
        }

        public async Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(int? empTypeId = null, int? leaveTypeId = null)
        {
            return await _repository.GetLeavePolicyAsync(empTypeId, leaveTypeId);
        }

        public async Task<LeavePolicyDto> GetLeavePolicyByIdAsync(int leavePolicyId)
        {
            return await _repository.GetLeavePolicyByIdAsync(leavePolicyId);
        }

        public async Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto)
        {
            var updatedEntity = await _repository.UpdateLeavePolicyAsync(leavePolicyDto);

            return updatedEntity;
        }
    }
}
