using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for offboarding approval workflow records.
    /// </summary>
    public class OffboardApprovalDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the approval record.
        /// </summary>
        public long ApprovalId { get; set; }

        /// <summary>
        /// Gets or sets the offboarding identifier that this approval is associated with.
        /// </summary>
        public long OffboardId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who is the approver.
        /// </summary>
        public int? ApproverId { get; set; }

		/// <summary>
		/// Gets or sets the approver name.
		/// </summary>
		public string? ApproverName { get; set; }

        /// <summary>
        /// Gets or sets the type of approval required for the associated operation.
        /// </summary>  
        [Required(ErrorMessage = "ApprovalType is required.")]
        public string ApprovalType { get; set; } = null!;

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
        /// Gets or sets the timestamp when the approval decision was made.
        /// </summary>
        public DateTime? DecidedAt { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this approval record is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who created this record.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who last edited this record.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when this record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when this record was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit log identifier associated with this record.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
