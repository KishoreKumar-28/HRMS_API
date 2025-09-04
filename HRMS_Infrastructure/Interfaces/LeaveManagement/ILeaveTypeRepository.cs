using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeaveTypeRepository
    {
        Task<IEnumerable<LeaveTypesDto>> GetAllLeaveTypesAsync();
        Task<IEnumerable<LeaveTypesDto>> GetLeaveTypesAsync(int? leaveTypeId = null);
        Task<bool> CreateLeaveTypeAsync(LeaveTypesDto leaveTypeDto);
        Task<bool> UpdateLeaveTypeAsync(LeaveTypesDto leaveTypeDto);
        Task<bool> DeleteLeaveTypeAsync(int leaveTypeId);
    }
}
