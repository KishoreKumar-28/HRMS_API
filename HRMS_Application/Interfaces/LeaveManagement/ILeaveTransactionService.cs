using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveTransactionService
    {
        Task<PagedResult<LeaveTransactionDto>> GetLeaveTransactionsAsync(LeaveHistoryQuery leaveHistoryQuery);
        Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id);
        Task<LeaveTransactionDto> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);
        Task<LeaveTransactionDto> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);
        Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy);
        Task<IEnumerable<LeaveTransactionDto>> GetLeaveTransactionsByEmployeeIdAsync(long empId);
    }
}
