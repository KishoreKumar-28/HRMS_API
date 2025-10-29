using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.Response;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Models.Response;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    /// <summary>
    /// Service interface for managing leave operations, including crediting, applying, approving, and calculating leave.
    /// </summary>
    public interface ILeaveManagerService
    {
        /// <summary>
        /// Credits leave entitlements to an employee based on policies.
        /// </summary>
        /// <param name="creditLeaveRequest">The request containing leave credit details.</param>
        /// <param name="createdBy">The ID of the user who created the request.</param>
        /// <returns>A list of leave entitlements.</returns>
        Task<List<LeaveEntitlementDto>> CreditEmployeeLeave(CreditLeaveRequest creditLeaveRequest, int createdBy);

        /// <summary>
        /// Applies for leave for an employee.
        /// </summary>
        /// <param name="applyLeaveRequest">The request containing leave application details.</param>
        /// <param name="createdBy">The ID of the user who created the request.</param>
        /// <returns>The result of the leave validation.</returns>
        Task<LeaveValidationResult> ApplyLeave(ApplyLeaveRequest applyLeaveRequest, int createdBy);

        /// <summary>
        /// Validates if an employee can apply for leave.
        /// </summary>
        /// <param name="empId">The ID of the employee.</param>
        /// <param name="startDate">The start date of the leave.</param>
        /// <param name="fromLeaveDayPart">The day part for the start date (e.g., full day, first half, second half).</param>
        /// <param name="endDate">The end date of the leave.</param>
        /// <param name="leaveTypeId">The ID of the leave type.</param>
        /// <param name="numberOfDays">The number of leave days.</param>
        /// <param name="toLeaveDayPart">The day part for the end date (optional).</param>
        /// <returns>The result of the leave validation.</returns>
        Task<LeaveValidationResult> CanApplyLeave(int empId, DateOnly startDate, int fromLeaveDayPart, DateOnly endDate, int leaveTypeId, decimal numberOfDays, int? toLeaveDayPart);

        /// <summary>
        /// Approves a leave application.
        /// </summary>
        /// <param name="LeaveTransactionId">The ID of the leave transaction.</param>
        /// <param name="approvedBy">The ID of the user who approved the leave.</param>
        /// <returns>True if the leave was approved; otherwise, false.</returns>
        Task<bool> ApproveLeave(long LeaveTransactionId, int approvedBy);

        /// <summary>
        /// Rejects a leave application.
        /// </summary>
        /// <param name="LeaveTransactionId">The ID of the leave transaction.</param>
        /// <param name="rejectedBy">The ID of the user who rejected the leave.</param>
        /// <returns>True if the leave was rejected; otherwise, false.</returns>
        Task<bool> RejectLeave(long LeaveTransactionId, int rejectedBy);

        /// <summary>
        /// Revokes an approved leave application.
        /// </summary>
        /// <param name="LeaveTransactionId">The ID of the leave transaction.</param>
        /// <param name="cancelledBy">The ID of the user who cancelled the leave.</param>
        /// <returns>True if the leave was revoked; otherwise, false.</returns>
        Task<bool> RevokeLeave(long LeaveTransactionId, int cancelledBy);

        /// <summary>
        /// Withdraws a pending leave application.
        /// </summary>
        /// <param name="LeaveTransactionId">The ID of the leave transaction.</param>
        /// <param name="withdrawnBy">The ID of the user who withdrew the leave.</param>
        /// <returns>True if the leave was withdrawn; otherwise, false.</returns>
        Task<bool> WithdrawLeave(long LeaveTransactionId, int withdrawnBy);

        /// <summary>
        /// Gets the leave history for an employee.
        /// </summary>
        /// <param name="query">The query parameters for retrieving leave history.</param>
        /// <returns>A paged result of leave transactions.</returns>
        Task<PagedResult<LeaveTransactionDto>> GetLeaveHistory(LeaveHistoryQuery query);

        /// <summary>
        /// Processes monthly leave credits for all eligible employees.
        /// </summary>
        /// <param name="year">The year to process credits for.</param>
        /// <param name="month">The month to process credits for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task ProcessMonthlyCreditsAsync(int year, short month, CancellationToken cancellationToken);

        /// <summary>
        /// Processes monthly leave carry forward for all eligible employees.
        /// </summary>
        /// <param name="year">The year to process for.</param>
        /// <param name="month">The month to process for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task ProcessMonthlyCarryForwardAsync(int year, short month, CancellationToken cancellationToken);

        /// <summary>
        /// Processes yearly leave carry forward for all eligible employees.
        /// </summary>
        /// <param name="year">The year to process carry forward for.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        Task ProcessYearlyCarryForwardAsync(int year, CancellationToken cancellationToken);

        /// <summary>
        /// Calculates the total leave days and calendar days for a given employee and leave period.
        /// </summary>
        /// <param name="employeeId">The ID of the employee.</param>
        /// <param name="leaveTypeId">The ID of the leave type.</param>
        /// <param name="fromDate">The start date of the leave.</param>
        /// <param name="fromLeaveDayPart">The day part for the start date (e.g., full day, first half, second half).</param>
        /// <param name="toDate">The end date of the leave.</param>
        /// <param name="toLeaveDayPart">The day part for the end date (optional).</param>
        /// <returns>A <see cref="LeaveDaysResponse"/> containing the calculated leave days and related information.</returns>
        Task<LeaveDaysResponse> CalculateLeaveDays(int employeeId, int leaveTypeId, DateOnly fromDate, int fromLeaveDayPart, DateOnly toDate, int? toLeaveDayPart);

        /// <summary>
        /// Determines whether the leave period for the specified employee and leave type is classified as a "sandwich leave".
        /// A sandwich leave typically refers to a leave period where holidays or weekly offs between two leave dates are also counted as leave days.
        /// </summary>
        /// <param name="employeeId">The ID of the employee.</param>
        /// <param name="leaveTypeId">The ID of the leave type.</param>
        /// <param name="fromDate">The start date of the leave period.</param>
        /// <param name="toDate">The end date of the leave period.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains true if the leave is a sandwich leave; otherwise, false.</returns>
        Task<bool> IsSandwichLeave(int employeeId, int leaveTypeId, DateOnly fromDate, DateOnly toDate);

        /// <summary>
        /// Validates the specified Comp Off request and credits the corresponding leave entitlement if the request is
        /// eligible.
        /// </summary>
        /// <param name="compOff">The Comp Off request to validate and credit. Must contain valid details for processing.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests. Pass this token to cancel the operation if needed.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a LeaveEntitlementDto reflecting
        /// the updated leave entitlement after crediting the Comp Off.</returns>
        Task<LeaveEntitlementDto> ValidateAndCreditCompOff(CompOffMaster compOff, CancellationToken cancellationToken);

        /// <summary>
        /// Performs bulk actions on leave transactions based on the specified status.
        /// </summary>
        /// <param name="LeaveTransactionIds">The IDs of the leave transactions.</param>
        /// <param name="status">The status to apply to the leave transactions (e.g., approved, rejected).</param>
        /// <param name="actionedBy">The ID of the user who actioned the leaves.</param>
        /// <returns>A <see cref="BulkLeaveActionResponse"/> containing the result of the bulk action, including processed and failed IDs.</returns>
        Task<BulkLeaveActionResponse> BulkLeaveAction(List<long> LeaveTransactionIds, int status, int actionedBy);
    }
}
