using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveTransactionService : ILeaveTransactionService
    {
        public Task<LeaveTransaction> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<LeaveTransactionDto>> GetAllLeaveTransactionAsync(long empId, bool? isApproved = null)
        {
            throw new NotImplementedException();
        }

        public Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<LeaveTransaction> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            throw new NotImplementedException();
        }
    }
}
