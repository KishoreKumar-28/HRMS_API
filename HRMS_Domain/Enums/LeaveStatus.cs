namespace HRMS_Domain.Enums
{
    /// <summary>
    /// Leave request status
    /// </summary>
    public enum LeaveStatus
    {
        /// <summary>
        /// Submitted, waiting for approval
        /// </summary>
        Pending = 0,
        /// <summary>
        /// Manager/Approver has approved
        /// </summary>
        Approved = 1,
        /// <summary>
        /// Manager/Approver has rejected
        /// </summary>
        Rejected = 2,
        /// <summary>
        /// Cancelled by employee or system when leave is already approved
        /// </summary>
        Cancelled = 3,
        /// <summary>
        /// Employee withdrew before approvals
        /// </summary>
        Withdrawn = 4
    }
}
