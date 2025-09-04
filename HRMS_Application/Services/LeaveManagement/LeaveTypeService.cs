using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly ILeaveTypeRepository _repository;

        public LeaveTypeService(ILeaveTypeRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            var existing = await _repository.GetLeaveTypesAsync();
            if (existing.Any(x => x.LeaveTypeName.Equals(leaveTypeDto.LeaveTypeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Leave type name already exists.");

            leaveTypeDto.IsActive = true;

            return await _repository.CreateLeaveTypeAsync(leaveTypeDto);
        }

        public async Task<bool> DeleteLeaveTypeAsync(int leaveTypeId)
        {
            // TODO: Allow delete only if leave type is not in use
            return await _repository.DeleteLeaveTypeAsync(leaveTypeId);
        }

        public async Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync()
        {
            var all = await _repository.GetAllLeaveTypesAsync();
            return all.Where(x => x.IsActive);
        }

        public async Task<IEnumerable<LeaveTypeDto>> GetLeaveTypesAsync(int? leaveTypeId = null)
        {
            var leaveTypes = await _repository.GetLeaveTypesAsync(leaveTypeId);
            return leaveTypes.Where(x => x.IsActive);
        }

        public async Task<bool> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            var existing = await _repository.GetLeaveTypesAsync();
            if (existing.Any(x => x.LeaveTypeName.Equals(leaveTypeDto.LeaveTypeName, StringComparison.OrdinalIgnoreCase)
                && x.LeaveTypeId != leaveTypeDto.LeaveTypeId))
                throw new InvalidOperationException("Leave type name already exists.");

            leaveTypeDto.UpdatedAt = DateTime.UtcNow;
            return await _repository.UpdateLeaveTypeAsync(leaveTypeDto);
        }
    }
}
