using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveEntitlementService
    {
        Task<LeaveEntitlementDto> GetLeaveEntitlementByIdAsync(long id);
        Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(int empId, int? empTypeId = null, int? leaveTypeId = null);
        Task<LeaveEntitlementDto> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);
        Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);
        Task<bool> DeleteLeaveEntitlementAsync(long leaveEntitlementId, int deletedBy);
    }
}
