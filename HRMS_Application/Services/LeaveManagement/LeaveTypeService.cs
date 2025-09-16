using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly ILeaveTypeRepository _repository;
        private readonly HRMSDbContext _context;
        public LeaveTypeService(ILeaveTypeRepository repository, HRMSDbContext context)
        {
            _repository = repository;
            _context = context;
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
             //   LeaveTypeId = createdEntity.LeaveTypeId,
                LeaveTypeName = createdEntity.LeaveTypeName,
           //     LeaveLimit = createdEntity.LeaveLimit,
                IsActive = createdEntity.IsActive,
                CreatedBy = createdEntity.CreatedBy,
                EditedBy = createdEntity.EditedBy,
                CreatedAt = createdEntity.CreatedAt,
                UpdatedAt = createdEntity.UpdatedAt,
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
            var existing = await _context.LeaveTypes
                                .AnyAsync(lt => lt.LeaveTypeName.ToLower() == leaveTypeDto.LeaveTypeName.ToLower()
                   && lt.LeaveTypeId != leaveTypeDto.LeaveTypeId);

            if (existing)
                throw new InvalidOperationException("Leave type name already exists.");


            var updatedEntity = await _repository.UpdateLeaveTypeAsync(leaveTypeDto);

            return new LeaveTypeDto
            {
           //     LeaveTypeId = updatedEntity.LeaveTypeId,
                LeaveTypeName = updatedEntity.LeaveTypeName,
          //      LeaveLimit = updatedEntity.LeaveLimit,
                IsActive = updatedEntity.IsActive,
                CreatedBy = updatedEntity.CreatedBy,
                EditedBy = updatedEntity.EditedBy,
                CreatedAt = updatedEntity.CreatedAt,
                UpdatedAt = updatedEntity.UpdatedAt,
                ReasonId = updatedEntity.ReasonId
            };
        }
    }
}
