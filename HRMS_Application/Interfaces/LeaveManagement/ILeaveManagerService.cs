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
        Task<decimal> GetLeaveBalance(int empId, int leaveTypeId);
        Task<decimal> CalculateLeaveDays(DateOnly fromDate, int fromLeaveDayPart, DateOnly toDate, int? toLeaveDayPart);
        Task ProcessMonthlyCreditsAsync(int year, int month, CancellationToken cancellationToken);
        Task ProcessMonthlyCarryForwardAsync(int year, int month, CancellationToken cancellationToken);
        Task ProcessYearlyCarryForwardAsync(int year, CancellationToken cancellationToken);
    }
}
