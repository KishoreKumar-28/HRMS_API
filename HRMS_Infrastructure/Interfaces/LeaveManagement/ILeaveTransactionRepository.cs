using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeaveTransactionRepository
    {
        Task<IQueryable<LeaveTransactionDto>> QueryLeaveTransactions();
        Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id);
        Task<LeaveTransaction> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);
        Task<LeaveTransaction> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);
        Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy);
        Task<IEnumerable<LeaveTransactionDto>> GetLeaveTransactionsByEmployeeIdAsync(long empId);
    }
}
