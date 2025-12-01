namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    /// <summary>
    /// Request model for sending reminder to a candidate with pending document submissions.
    /// </summary>
    public class SendReminderToPendingDocsCandidatesRequest
    {
        /// <summary>
        /// Gets or sets the candidate user ID to send reminder to.
        /// </summary>
        public int CandidateId { get; set; }
    }
}
