

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Query parameters for filtering offboarding approval records.
    /// </summary>
    public class ApprovalsQuery
    {
        /// <summary>
        /// Gets or sets the approval identifier to filter by.
        /// </summary>
        public int? ApprovalId { get; set; } = null;

        /// <summary>
        /// Gets or sets the approver identifier to filter by.
        /// </summary>
        public int? ApproverId { get; set; } = null;

        /// <summary>
        /// Gets or sets the decision status to filter by (e.g., Approved, Rejected, Pending).
        /// </summary>
        public string? Decision { get; set; } = null;
    }
}
