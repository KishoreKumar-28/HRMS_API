using HRMS_Domain.Models.DTOs.WFHManagement;

namespace HRMS_Application.Interfaces.WFHManagement
{
    /// <summary>
    /// Provides notification services for WFH application events such as review, approval, and response (approval or rejection).
    /// </summary>
    public interface IWfhNotificationService
    {
        /// <summary>
        /// Sends a notification to relevant parties when a WFH application is under review.
        /// </summary>
        /// <param name="wfhTransaction">The details of the WFH transaction being reviewed.</param>
        /// <returns>A task representing the asynchronous notification operation.</returns>
        Task NotifyWfhApplicationReview(WfhTransactionDto wfhTransaction);

        /// <summary>
        /// Sends a notification to relevant parties when a WFH application has received a response (approved or rejected).
        /// </summary>
        /// <param name="wfhTransaction">The details of the WFH transaction that has been responded to.</param>
        /// <returns>A task representing the asynchronous notification operation.</returns>
        Task NotifyWfhApplicationResponse(WfhTransactionDto wfhTransaction);

        /// <summary>
        /// Sends notifications when an approved WFH request is automatically overridden by an approved leave request.
        /// Notifies both the employee and their reporting manager about the WFH revocation.
        /// </summary>
        /// <param name="wfhTransaction">The WFH transaction that was overridden.</param>
        /// <param name="leaveTransactionId">The leave transaction ID that caused the override.</param>
        /// <returns>A task representing the asynchronous notification operation.</returns>
        Task NotifyWfhOverriddenByLeave(WfhTransactionDto wfhTransaction, long leaveTransactionId);
    }
}
