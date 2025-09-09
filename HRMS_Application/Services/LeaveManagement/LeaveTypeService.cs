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

        public async Task<LeaveTypeDto> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            var existing = await _repository.GetAllLeaveTypesAsync();
            if (existing.Any(x => x.LeaveTypeName.Equals(leaveTypeDto.LeaveTypeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Leave type name already exists.");

            leaveTypeDto.IsActive = true;

            var createdEntity = await _repository.CreateLeaveTypeAsync(leaveTypeDto);

            return new LeaveTypeDto
            {
                LeaveTypeId = createdEntity.LeaveTypeId,
                LeaveTypeName = createdEntity.LeaveTypeName,
                LeaveLimit = createdEntity.LeaveLimit,
                IsActive = createdEntity.IsActive,
                CreatedBy = createdEntity.CreatedBy,
                ReasonId = createdEntity.ReasonId
            };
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

        public async Task<LeaveTypeDto> GetLeaveTypeAsync(int? leaveTypeId = null)
        {
            var leaveType = await _repository.GetLeaveTypeAsync(leaveTypeId);
            return leaveType;
        }

        public async Task<LeaveTypeDto> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto)
        {
            var existing = await _repository.GetAllLeaveTypesAsync();
            if (existing.Any(x => x.LeaveTypeName.Equals(leaveTypeDto.LeaveTypeName, StringComparison.OrdinalIgnoreCase)
                && x.LeaveTypeId != leaveTypeDto.LeaveTypeId))
                throw new InvalidOperationException("Leave type name already exists.");

            leaveTypeDto.UpdatedAt = DateTime.UtcNow;
            
            var updatedEntity = await _repository.UpdateLeaveTypeAsync(leaveTypeDto);

            return new LeaveTypeDto
            {
                LeaveTypeId = updatedEntity.LeaveTypeId,
                LeaveTypeName = updatedEntity.LeaveTypeName,
                LeaveLimit = updatedEntity.LeaveLimit,
                IsActive = updatedEntity.IsActive,
                CreatedBy = updatedEntity.CreatedBy,
                ReasonId = updatedEntity.ReasonId
            };
        }
    }
}
