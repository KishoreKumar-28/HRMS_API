using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    /// <summary>
    /// Service for managing leave types in the HRMS system.
    /// </summary>
    public interface ILeaveTypeService
    {
        /// <inheritdoc />
        Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync();

        /// <inheritdoc />
        Task<LeaveTypeDto> GetLeaveTypeAsync(int? leaveTypeId = null);

        /// <inheritdoc />
        Task<LeaveTypeDto> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);

        /// <inheritdoc />
        Task<LeaveTypeDto> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);

        /// <inheritdoc />
        Task<bool> DeleteLeaveTypeAsync(int leaveTypeId, int deletedBy);
    }
}
