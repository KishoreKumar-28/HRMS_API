using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveManagerService
    {
        Task<LeaveEntitlementDto> CreditEmployeeLeave(long employeeId);
    }
}
