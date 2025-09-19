using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Request;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveManagerService
    {
        Task<List<LeaveEntitlementDto>> CreditEmployeeLeave(CreditLeaveRequest creditLeaveRequest);
        Task<bool> ApplyLeave(ApplyLeaveRequest applyLeaveRequest);
        Task<bool> CanApplyLeave(int empId, DateOnly startDate, DateOnly endDate, int leaveTypeId);
        Task<bool> ApproveLeave(ApplyLeaveRequest applyLeaveRequest);
        Task<bool> RejectLeave(ApplyLeaveRequest applyLeaveRequest);
        Task<bool> CancelLeave(ApplyLeaveRequest applyLeaveRequest);
        Task<List<LeaveTransactionDto>> GetLeaveHistory(int empId);
        Task<int> GetLeaveBalance(int empId, int leaveTypeId);
    }
}
