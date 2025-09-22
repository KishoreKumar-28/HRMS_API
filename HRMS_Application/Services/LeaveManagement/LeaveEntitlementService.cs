using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveEntitlementService : ILeaveEntitlementService
    {
        private readonly ILeaveEntitlementRepository _repository;
        private readonly HRMSDbContext _context;

        public LeaveEntitlementService(ILeaveEntitlementRepository repository, HRMSDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<LeaveEntitlementDto> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            var createdEntity = await _repository.CreateLeaveEntitlementAsync(leaveEntitlementDto);

            return new LeaveEntitlementDto
            {
                LeaveEntitlementId = createdEntity.LeaveEntitlementId,
                EmpId = createdEntity.EmpId,
                LeaveTypeId = createdEntity.LeaveTypeId,
                EmpTypeId = createdEntity.EmpTypeId,
                Year = createdEntity.Year,
                TotalAllocated = createdEntity.TotalAllocated,
                TotalUsed = createdEntity.TotalUsed,
                IsActive = createdEntity.IsActive,
                CreatedBy = createdEntity.CreatedBy,
                EditedBy = createdEntity.EditedBy,
                CreatedAt = createdEntity.CreatedAt,
                UpdatedAt = createdEntity.UpdatedAt,
                AuditId = createdEntity.AuditId
            };
        }

        public async Task<bool> DeleteLeaveEntitlementAsync(long leaveEntitlementId, int deletedBy)
        {
            // TODO: Allow delete only if leave entitlement is not in use
            return await _repository.DeleteLeaveEntitlementAsync(leaveEntitlementId, deletedBy);
        }

        public async Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(int empId, int? empTypeId = null, int? leaveTypeId = null)
        {
            return await _repository.GetLeaveEntitlementAsync(empId, empTypeId, leaveTypeId);
        }

        public async Task<LeaveEntitlementDto> GetLeaveEntitlementByIdAsync(long id)
        {
            return await _repository.GetLeaveEntitlementByIdAsync(id);
        }

        public async Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            var updatedEntity = await _repository.UpdateLeaveEntitlementAsync(leaveEntitlementDto);

            return new LeaveEntitlementDto
            {
                LeaveEntitlementId = updatedEntity.LeaveEntitlementId,
                EmpId = updatedEntity.EmpId,
                LeaveTypeId = updatedEntity.LeaveTypeId,
                EmpTypeId = updatedEntity.EmpTypeId,
                Year = updatedEntity.Year,
                TotalAllocated = updatedEntity.TotalAllocated,
                TotalUsed = updatedEntity.TotalUsed,
                IsActive = updatedEntity.IsActive,
                CreatedBy = updatedEntity.CreatedBy,
                EditedBy = updatedEntity.EditedBy,
                CreatedAt = updatedEntity.CreatedAt,
                UpdatedAt = updatedEntity.UpdatedAt,
                AuditId = updatedEntity.AuditId
            };
        }
    }
}
