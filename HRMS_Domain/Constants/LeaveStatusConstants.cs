namespace HRMS_Domain.Constants
{
    /// <summary>
    /// Leave request status constants
    /// </summary>
    public static class LeaveStatusConstants
    {
        /// <summary>
        /// Submitted, waiting for approval
        /// </summary>
        public const int Pending = 0;

        /// <summary>
        /// Manager/Approver has approved
        /// </summary>
        public const int Approved = 1;

        /// <summary>
        /// Manager/Approver has rejected
        /// </summary>
        public const int Rejected = 2;

        /// <summary>
        /// Cancelled by employee or system when leave is already approved
        /// </summary>
        public const int Cancelled = 3;

        /// <summary>
        /// Employee withdrew before approvals
        /// </summary>
        public const int Withdrawn = 4;

        /// <summary>
        /// Gets the display text for a leave status
        /// </summary>
        public static string ToDisplayText(int status)
        {
            return status switch
            {
                Pending => "Pending",
                Approved => "Approved",
                Rejected => "Rejected",
                Cancelled => "Cancelled",
                Withdrawn => "Withdrawn",
                _ => "Unknown"
            };
        }
    }
}
