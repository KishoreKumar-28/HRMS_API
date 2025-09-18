using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeaveTransactionRepository
    {
        Task<IEnumerable<LeaveTransactionDto>> GetAllLeaveTransactionAsync(long empId);
        Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id);
        Task<LeaveTransactionDto> GetLeaveTransactionByStatusAsync(bool isApproved, long? empId = null, long? leaveTypeId = null);
        Task<LeaveTransaction> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);
        Task<LeaveTransaction> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto);
        Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy);
    }
}
