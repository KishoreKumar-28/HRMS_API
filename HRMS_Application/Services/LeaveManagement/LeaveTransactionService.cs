using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveTransactionService : ILeaveTransactionService
    {
        private readonly ILeaveTransactionRepository _repository;
        private readonly HRMSDbContext _context;

        public LeaveTransactionService(ILeaveTransactionRepository repository, HRMSDbContext context)
        {
            _repository = repository;
            _context = context;
        }
        public async Task<LeaveTransactionDto> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            var createdEntity = await _repository.CreateLeaveTransactionAsync(leaveTransactionDto);

            return new LeaveTransactionDto
            {
                LeaveTransactionId = createdEntity.LeaveTransactionId,
                EmpId = createdEntity.EmpId,
                LeaveTypeId = createdEntity.LeaveTypeId,
                FromDate = createdEntity.FromDate,
                FromLeaveDayPart = createdEntity.FromLeaveDayPart,
                ToDate = createdEntity.ToDate,
                ToLeaveDayPart = createdEntity.ToLeaveDayPart,
                NumberOfDays = createdEntity.NumberOfDays,
                LeaveReason = createdEntity.LeaveReason,
                LeaveDetail = createdEntity.LeaveDetail,
                LeaveStatus = createdEntity.LeaveStatus,
                StatusChangedBy = createdEntity.StatusChangedBy,
                IsActive = createdEntity.IsActive,
                CreatedBy = createdEntity.CreatedBy,
                EditedBy = createdEntity.EditedBy,
                CreatedAt = createdEntity.CreatedAt,
                UpdatedAt = createdEntity.UpdatedAt,
                AuditId = createdEntity.AuditId
            };
        }

        public async Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy)
        {
            return await _repository.DeleteLeaveTransactionAsync(leaveTransactionId, deletedBy);
        }

        public async Task<IEnumerable<LeaveTransactionDto>> GetLeaveTransactionsAsync(LeaveHistoryQuery leaveHistoryQuery)
        {
            return await _repository.GetLeaveTransactionsAsync(leaveHistoryQuery);
        }

        public async Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id)
        {
            return await _repository.GetLeaveTransactionByIdAsync(id);
        }

        public async Task<LeaveTransactionDto> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            var updatedEntity = await _repository.UpdateLeaveTransactionAsync(leaveTransactionDto);

            return new LeaveTransactionDto
            {
                LeaveTransactionId = updatedEntity.LeaveTransactionId,
                EmpId = updatedEntity.EmpId,
                LeaveTypeId = updatedEntity.LeaveTypeId,
                FromDate = updatedEntity.FromDate,
                FromLeaveDayPart = updatedEntity.FromLeaveDayPart,
                ToDate = updatedEntity.ToDate,
                ToLeaveDayPart = updatedEntity.ToLeaveDayPart,
                NumberOfDays = updatedEntity.NumberOfDays,
                LeaveReason = updatedEntity.LeaveReason,
                LeaveDetail = updatedEntity.LeaveDetail,
                LeaveStatus = updatedEntity.LeaveStatus,
                StatusChangedBy = updatedEntity.StatusChangedBy,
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
