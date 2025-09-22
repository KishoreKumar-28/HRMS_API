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

            return new LeavePolicyDto
            {
                LeavePolicyId = createdEntity.LeavePolicyId,
                EmpTypeId = createdEntity.EmpTypeId,
                LeaveTypeId = createdEntity.LeaveTypeId,
                YearlyLeaveLimit = createdEntity.YearlyLeaveLimit,
                IsCarryForward = createdEntity.IsCarryForward,
                MaxCarryForwardInMonths = createdEntity.MaxCarryForwardInMonths,
                IsMonthlyCredit = createdEntity.IsMonthlyCredit,
                MonthlyCredit = createdEntity.MonthlyCredit,
                IsActive = createdEntity.IsActive,
                CreatedBy = createdEntity.CreatedBy,
                EditedBy = createdEntity.EditedBy,
                CreatedAt = createdEntity.CreatedAt,
                UpdatedAt = createdEntity.UpdatedAt,
                AuditId = createdEntity.AuditId
            };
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

            return new LeavePolicyDto
            {
                LeavePolicyId = updatedEntity.LeavePolicyId,
                EmpTypeId = updatedEntity.EmpTypeId,
                LeaveTypeId = updatedEntity.LeaveTypeId,
                YearlyLeaveLimit = updatedEntity.YearlyLeaveLimit,
                IsCarryForward = updatedEntity.IsCarryForward,
                MaxCarryForwardInMonths = updatedEntity.MaxCarryForwardInMonths,
                IsMonthlyCredit = updatedEntity.IsMonthlyCredit,
                MonthlyCredit = updatedEntity.MonthlyCredit,
                IsActive = updatedEntity.IsActive,
                CreatedBy = updatedEntity.CreatedBy,
                EditedBy = updatedEntity.EditedBy,
                UpdatedAt = updatedEntity.UpdatedAt,
                AuditId = updatedEntity.AuditId
            };
        }
    }
}
