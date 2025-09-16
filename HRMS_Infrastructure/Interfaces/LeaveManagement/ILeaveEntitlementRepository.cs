using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeaveEntitlementRepository
    {
        Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(
            long id,
            int? empId = null,
            int? empTypeId = null,
            int? leaveTypeId = null);
        Task<LeaveEntitlement> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);
        Task<LeaveEntitlement> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);
        Task<bool> DeleteLeaveEntitlementAsync(int leaveEntitlementId, int deletedBy);
    }
}
