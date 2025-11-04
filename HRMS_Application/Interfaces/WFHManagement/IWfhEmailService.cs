using HRMS_Domain.Models.DTOs.WFHManagement;

namespace HRMS_Application.Interfaces.WFHManagement
{
    /// <summary>
    /// Service for sending work from home related emails, such as approval and response notifications.
    /// </summary>
    public interface IWfhEmailService
    {
        /// <summary>
        /// Sends an email for work from home approval request.
        /// </summary>
        /// <param name="wfhTransactionDto">The work from home transaction details.</param>
        /// <returns>True if the email was sent successfully; otherwise, false.</returns>
        Task<bool> SendForApproval(WfhTransactionDto wfhTransactionDto);

        /// <summary>
        /// Sends an email with the response to a work from home request (approved/rejected).
        /// </summary>
        /// <param name="wfhTransactionDto">The work from home transaction details.</param>
        /// <returns>True if the email was sent successfully; otherwise, false.</returns>
        Task<bool> SendLeaveResponse(WfhTransactionDto wfhTransactionDto);
    }
}
