using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveTypeService
    {
        Task<IEnumerable<LeaveTypesDto>> GetAllLeaveTypesAsync();
        Task<IEnumerable<LeaveTypesDto>> GetLeaveTypesAsync(int? leaveTypeId = null);
        Task<bool> CreateLeaveTypeAsync(LeaveTypesDto leaveTypeDto);
        Task<bool> UpdateLeaveTypeAsync(LeaveTypesDto leaveTypeDto);
        Task<bool> DeleteLeaveTypeAsync(int leaveTypeId);
    }
}
