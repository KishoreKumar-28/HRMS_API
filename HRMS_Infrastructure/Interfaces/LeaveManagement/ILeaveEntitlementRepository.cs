using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    /// <summary>
    /// Repository interface for managing leave entitlements in the HRMS system.
    /// </summary>
    public interface ILeaveEntitlementRepository
    {
        /// <summary>
        /// Gets a leave entitlement by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the leave entitlement.</param>
        /// <returns>The leave entitlement DTO.</returns>
        Task<LeaveEntitlementDto> GetLeaveEntitlementByIdAsync(long id);

        /// <summary>
        /// Gets leave entitlements for an employee, optionally filtered by employee type, leave type, and year.
        /// </summary>
        /// <param name="empId">The employee's unique identifier.</param>
        /// <param name="empTypeId">Optional employee type identifier.</param>
        /// <param name="leaveTypeId">Optional leave type identifier.</param>
        /// <param name="year">Optional year.</param>
        /// <returns>A collection of leave entitlement DTOs.</returns>
        Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(int empId, int? empTypeId = null, int? leaveTypeId = null, short? year = null);

        /// <summary>
        /// Creates a new leave entitlement.
        /// </summary>
        /// <param name="leaveEntitlementDto">The leave entitlement DTO to create.</param>
        /// <returns>The created leave entitlement DTO.</returns>
        Task<LeaveEntitlementDto> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);

        /// <summary>
        /// Updates an existing leave entitlement.
        /// </summary>
        /// <param name="leaveEntitlementDto">The leave entitlement DTO to update.</param>
        /// <returns>The updated leave entitlement DTO.</returns>
        Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto);

        /// <summary>
        /// Deletes a leave entitlement by its unique identifier.
        /// </summary>
        /// <param name="leaveEntitlementId">The unique identifier of the leave entitlement to delete.</param>
        /// <param name="deletedBy">The identifier of the user performing the deletion.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        Task<bool> DeleteLeaveEntitlementAsync(long leaveEntitlementId, int deletedBy);
    }
}
