using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveEntitlementService
    {
        Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(
            long id,
            int? empId = null,
            int? empTypeId = null,
            int? leaveTypeId = null);
        Task<LeaveEntitlementDto> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);
        Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);
        Task<bool> DeleteLeaveEntitlementAsync(int leaveEntitlementId, int deletedBy);
    }
}
