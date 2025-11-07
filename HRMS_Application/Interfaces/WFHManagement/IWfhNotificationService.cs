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
    }
}
