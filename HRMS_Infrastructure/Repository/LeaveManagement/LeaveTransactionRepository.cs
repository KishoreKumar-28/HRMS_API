using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Infrastructure.Repository.LeaveManagement
{
    public class LeaveTransactionRepository : ILeaveTransactionRepository
    {
        public Task<LeaveTransactionDto> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteLeaveTransactionAsync(int leaveTransactionId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<LeaveTransactionDto>> GetAllLeaveTransactionAsync(long empId)
        {
            throw new NotImplementedException();
        }

        public Task<LeaveTransactionDto> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            throw new NotImplementedException();
        }
    }
}
