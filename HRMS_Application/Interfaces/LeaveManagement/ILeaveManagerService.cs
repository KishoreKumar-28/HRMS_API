using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Request;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveManagerService
    {
        Task<List<LeaveEntitlementDto>> CreditEmployeeLeave(CreditLeaveRequest creditLeaveRequest);
    }
}
