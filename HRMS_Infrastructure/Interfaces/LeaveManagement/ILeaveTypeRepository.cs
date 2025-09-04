using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeaveTypeRepository
    {
        Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync();
        Task<IEnumerable<LeaveTypeDto>> GetLeaveTypesAsync(int? leaveTypeId = null);
        Task<bool> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);
        Task<bool> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);
        Task<bool> DeleteLeaveTypeAsync(int leaveTypeId);
    }
}
