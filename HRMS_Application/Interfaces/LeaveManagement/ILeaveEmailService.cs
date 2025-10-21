using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    /// <summary>
    /// Service for sending leave-related emails, such as approval and response notifications.
    /// </summary>
    public interface ILeaveEmailService
    {
        /// <summary>
        /// Sends an email for leave approval request.
        /// </summary>
        /// <param name="leaveTransactionDto">The leave transaction details.</param>
        /// <returns>True if the email was sent successfully; otherwise, false.</returns>
        Task<bool> SendForApproval(LeaveTransactionDto leaveTransactionDto);

        /// <summary>
        /// Sends an email with the response to a leave request (approved/rejected).
        /// </summary>
        /// <param name="leaveTransactionDto">The leave transaction details.</param>
        /// <returns>True if the email was sent successfully; otherwise, false.</returns>
        Task<bool> SendLeaveResponse(LeaveTransactionDto leaveTransactionDto);
    }
}
