using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    /// <summary>
    /// Repository interface for managing leave types in the HRMS system.
    /// </summary>
    public interface ILeaveTypeRepository
    {
        /// <summary>
        /// Retrieves all leave types.
        /// </summary>
        /// <returns>A collection of leave type DTOs.</returns>
        Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync();

        /// <summary>
        /// Retrieves a leave type by its ID.
        /// </summary>
        /// <param name="leaveTypeId">The ID of the leave type.</param>
        /// <returns>The leave type DTO if found.</returns>
        Task<LeaveTypeDto> GetLeaveTypeAsync(int? leaveTypeId = null);

        /// <summary>
        /// Creates a new leave type.
        /// </summary>
        /// <param name="leaveTypeDto">The leave type DTO to create.</param>
        /// <returns>The created leave type DTO.</returns>
        Task<LeaveTypeDto> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);

        /// <summary>
        /// Updates an existing leave type.
        /// </summary>
        /// <param name="leaveTypeDto">The leave type DTO to update.</param>
        /// <returns>The updated leave type DTO.</returns>
        Task<LeaveTypeDto> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);

        /// <summary>
        /// Deletes a leave type by its ID.
        /// </summary>
        /// <param name="leaveTypeId">The ID of the leave type to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful; otherwise, false.</returns>
        Task<bool> DeleteLeaveTypeAsync(int leaveTypeId, int deletedBy);
    }
}
