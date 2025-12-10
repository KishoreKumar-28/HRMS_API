namespace HRMS_Application.Interfaces.Shared
{
    /// <summary>
    /// Service for resolving conflicts between Leave and WFH requests.
    /// This service breaks circular dependencies by providing a centralized conflict resolution mechanism.
    /// </summary>
    public interface IConflictResolutionService
    {
        /// <summary>
        /// Revokes conflicting leave requests when a WFH is approved.
        /// </summary>
        /// <param name="wfhTransactionId">The WFH transaction ID that was approved</param>
        /// <param name="empId">The employee ID</param>
        /// <param name="fromDate">Start date of WFH</param>
        /// <param name="toDate">End date of WFH</param>
        /// <param name="revokedBy">User ID who initiated the revocation</param>
        /// <returns>Number of leave requests revoked</returns>
        Task<int> RevokeConflictingLeavesAsync(long wfhTransactionId, int empId, DateOnly fromDate, DateOnly toDate, int revokedBy);

        /// <summary>
        /// Revokes conflicting WFH requests when a leave is approved.
        /// </summary>
        /// <param name="leaveTransactionId">The leave transaction ID that was approved</param>
        /// <param name="empId">The employee ID</param>
        /// <param name="fromDate">Start date of leave</param>
        /// <param name="toDate">End date of leave</param>
        /// <param name="revokedBy">User ID who initiated the revocation</param>
        /// <returns>Number of WFH requests revoked</returns>
        Task<int> RevokeConflictingWfhAsync(long leaveTransactionId, int empId, DateOnly fromDate, DateOnly toDate, int revokedBy);
    }
}
