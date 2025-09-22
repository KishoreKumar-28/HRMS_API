using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeaveTypeRepository
    {
        Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync();
        Task<LeaveTypeDto> GetLeaveTypeAsync(int? leaveTypeId = null);
        Task<LeaveType> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);
        Task<LeaveType> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);
        Task<bool> DeleteLeaveTypeAsync(int leaveTypeId, int deletedBy);
    }
}
