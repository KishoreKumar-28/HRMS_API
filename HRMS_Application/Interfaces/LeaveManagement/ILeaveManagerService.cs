using HRMS_Domain.Models.DTOs.LeaveManagement;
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
        Task<decimal> CalculateLeaveDays(DateOnly fromDate, int fromLeaveDayPart, DateOnly toDate, int? toLeaveDayPart);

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

        Task<decimal> CalculateLeaveDays(int employeeId, DateOnly fromDate, int fromLeaveDayPart, DateOnly toDate, int? toLeaveDayPart);
    }
}
