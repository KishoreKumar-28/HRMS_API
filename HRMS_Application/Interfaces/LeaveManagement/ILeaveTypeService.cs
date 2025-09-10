using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveTypeService
    {
        Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync();
        Task<LeaveTypeDto> GetLeaveTypeAsync(int? leaveTypeId = null);
        Task<LeaveTypeDto> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);
        Task<LeaveTypeDto> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);
        Task<bool> DeleteLeaveTypeAsync(int leaveTypeId);
    }
}
