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
            return await _repository.CreateLeaveTransactionAsync(leaveTransactionDto);
        }

        public async Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy)
        {
            return await _repository.DeleteLeaveTransactionAsync(leaveTransactionId, deletedBy);
        }

        public async Task<IEnumerable<LeaveTransactionDto>> GetAllLeaveTransactionAsync(long empId, bool? isApproved = null)
        {
            return await _repository.GetAllLeaveTransactionAsync(empId, isApproved);
        }

        public async Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id)
        {

            return await _repository.GetLeaveTransactionByIdAsync(id);
        }

        public async Task<LeaveTransactionDto> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            return await _repository.UpdateLeaveTransactionAsync(leaveTransactionDto);
        }
    }
}
