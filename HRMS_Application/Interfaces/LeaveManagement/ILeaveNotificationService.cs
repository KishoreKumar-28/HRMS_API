using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    /// <summary>
    /// Provides notification services for leave application events such as review, approval, and rejection.
    /// </summary>
    public interface ILeaveNotificationService
    {
        /// <summary>
        /// Notifies relevant parties when a leave application is under review.
        /// </summary>
        /// <param name="leaveTransaction">The leave transaction details.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task NotifyLeaveApplicationReview(LeaveTransactionDto leaveTransaction);

        /// <summary>
        /// Notifies relevant parties when a leave application has been approved.
        /// </summary>
        /// <param name="leaveTransaction">The leave transaction details.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task NotifyLeaveApplicationResponse(LeaveTransactionDto leaveTransaction);
    }
}
