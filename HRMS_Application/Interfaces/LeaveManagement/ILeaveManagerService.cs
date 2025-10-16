using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.Response;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveManagerService
    {
        Task<List<LeaveEntitlementDto>> CreditEmployeeLeave(CreditLeaveRequest creditLeaveRequest, int createdBy);
        Task<LeaveValidationResult> ApplyLeave(ApplyLeaveRequest applyLeaveRequest, int createdBy);
        Task<LeaveValidationResult> CanApplyLeave(int empId, DateOnly startDate, int fromLeaveDayPart, DateOnly endDate, int leaveTypeId, decimal numberOfDays, int? toLeaveDayPart);
        Task<bool> ApproveLeave(long LeaveTransactionId, int approvedBy);
        Task<bool> RejectLeave(long LeaveTransactionId, int rejectedBy);
        Task<bool> CancelLeave(long LeaveTransactionId, int cancelledBy);
        Task<bool> WithdrawLeave(long LeaveTransactionId, int withdrawnBy);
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
    }
}
