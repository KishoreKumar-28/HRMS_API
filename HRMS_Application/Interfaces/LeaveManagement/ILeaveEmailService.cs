using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveEmailService
    {
        Task<bool> SendForApproval(LeaveTransactionDto leaveTransactionDto);

        Task<bool> SendLeaveResponse(LeaveTransactionDto leaveTransactionDto);
    }
}
