using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    /// <summary>
    /// Provides notification services for leave application events such as review, approval, and response (approval or rejection).
    /// </summary>
    public interface ILeaveNotificationService
    {
        /// <summary>
        /// Sends a notification to relevant parties when a leave application is under review.
        /// </summary>
        /// <param name="leaveTransaction">The details of the leave transaction being reviewed.</param>
        /// <returns>A task representing the asynchronous notification operation.</returns>
        Task NotifyLeaveApplicationReview(LeaveTransactionDto leaveTransaction);

        /// <summary>
        /// Sends a notification to relevant parties when a leave application has received a response (approved or rejected).
        /// </summary>
        /// <param name="leaveTransaction">The details of the leave transaction that has been responded to.</param>
        /// <returns>A task representing the asynchronous notification operation.</returns>
        Task NotifyLeaveApplicationResponse(LeaveTransactionDto leaveTransaction);
    }
}
