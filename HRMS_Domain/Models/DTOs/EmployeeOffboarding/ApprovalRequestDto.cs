namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for submitting an offboarding approval decision.
    /// </summary>
    public class ApprovalRequestDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the approval record.
        /// </summary>
        public long ApprovalId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user submitting the approval.
        /// Can be null for HR approvals.
        /// </summary>
        public int? ApproverId { get; set; }

        /// <summary>
        /// Gets or sets the role of the approver (e.g., Manager, HR).
        /// </summary>
        public string ApproverRole { get; set; } = null!;

        /// <summary>
        /// Gets or sets the approval decision (e.g., Approved, Rejected, Pending).
        /// </summary>
        public string Decision { get; set; } = null!;

        /// <summary>
        /// Gets or sets optional feedback or comments from the approver.
        /// </summary>
        public string? Feedback { get; set; }

        /// <summary>
        /// Gets or sets the employment end date, if being modified by the approver.
        /// </summary>
        public DateOnly? EmploymentEndDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the notice period is waived.
        /// </summary>
        public bool? IsNoticeWaived { get; set; }
    }
}
