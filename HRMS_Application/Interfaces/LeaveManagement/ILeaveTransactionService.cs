using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveTransactionService
    {
        Task<IEnumerable<LeaveTransactionDto>> GetAllLeaveTransactionAsync(long empId, bool? isApproved = null);
        Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id);
        Task<LeaveTransaction> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);
        Task<LeaveTransaction> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);
        Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy);
    }
}
