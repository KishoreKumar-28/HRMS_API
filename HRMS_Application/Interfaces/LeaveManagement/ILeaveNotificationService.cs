using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveNotificationService
    {
        Task NotifyLeaveApplicationReview(LeaveTransactionDto leaveTransaction);
        Task NotifyLeaveApplicationApproved(LeaveTransactionDto leaveTransaction);
        Task NotifyLeaveApplicationRejected(LeaveTransactionDto leaveTransaction);
    }
}
