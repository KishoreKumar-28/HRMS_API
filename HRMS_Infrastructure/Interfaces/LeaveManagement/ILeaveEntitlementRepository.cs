using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeaveEntitlementRepository
    {
        Task<LeaveEntitlementDto> GetLeaveEntitlementByIdAsync(long id);
        Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(int empId, int? empTypeId = null, int? leaveTypeId = null, short? year = null);
        Task<LeaveEntitlementDto> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);
        Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);
        Task<bool> DeleteLeaveEntitlementAsync(long leaveEntitlementId, int deletedBy);
    }
}
