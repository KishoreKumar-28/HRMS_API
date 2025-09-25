namespace HRMS_Domain.Constants
{
    public class LeaveConstants
    {
        /// <summary>
        /// Submitted, waiting for approval
        /// </summary>
        public const string StatusPending = "Pending";
        /// <summary>
        /// Manager/Approver has approved
        /// </summary>
        public const string StatusApproved = "Approved";
        /// <summary>
        /// Manager/Approver has rejected
        /// </summary>
        public const string StatusRejected = "Rejected";
        /// <summary>
        /// Cancelled by employee or system when leave is already approved
        /// </summary>
        public const string StatusCancelled = "Cancelled";
        /// <summary>
        /// Employee withdrew before approvals
        /// </summary>
        public const string StatusWithdrawn = "Withdrawn";
    }
}
