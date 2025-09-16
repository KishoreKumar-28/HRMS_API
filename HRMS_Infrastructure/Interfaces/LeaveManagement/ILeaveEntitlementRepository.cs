using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeaveEntitlementRepository
    {
        Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(
            int id,
            int? empId = null,
            int? empTypeId = null,
            int? leaveTypeId = null);
        Task<LeaveEntitlementDto> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);
        Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);
        Task<bool> DeleteLeaveEntitlementAsync(int leaveEntitlementId, int deletedBy);
    }
}
