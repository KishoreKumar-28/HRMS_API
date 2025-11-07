using HRMS_Domain.Models.DTOs.LeaveManagement;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    /// <summary>
    /// Service for managing leave types in the HRMS system.
    /// </summary>
    public interface ILeaveTypeService
    {
        /// <summary>
        /// Retrieves all active leave types.
        /// </summary>
        /// <returns>A collection of leave types ordered by creation date.</returns>
        Task<IEnumerable<LeaveTypeDto>> GetAllLeaveTypesAsync();

        /// <summary>
        /// Retrieves a specific leave type by its ID.
        /// </summary>
        /// <param name="leaveTypeId">The ID of the leave type to retrieve.</param>
        /// <returns>The leave type with the specified ID if found.</returns>
        /// <exception cref="ArgumentException">Thrown when leaveTypeId is null.</exception>
        Task<LeaveTypeDto> GetLeaveTypeAsync(int? leaveTypeId = null);

        /// <summary>
        /// Creates a new leave type.
        /// </summary>
        /// <param name="leaveTypeDto">The leave type data to create.</param>
        /// <returns>The newly created leave type.</returns>
        /// <exception cref="ArgumentNullException">Thrown when leaveTypeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when leave type name or short code already exists.</exception>
        Task<LeaveTypeDto> CreateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);

        /// <summary>
        /// Updates an existing leave type.
        /// </summary>
        /// <param name="leaveTypeDto">The leave type data with updated values.</param>
        /// <returns>The updated leave type.</returns>
        /// <exception cref="ArgumentNullException">Thrown when leaveTypeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when leave type name or short code already exists.</exception>
        Task<LeaveTypeDto> UpdateLeaveTypeAsync(LeaveTypeDto leaveTypeDto);

        /// <summary>
        /// Deletes a leave type by its ID.
        /// </summary>
        /// <param name="leaveTypeId">The ID of the leave type to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, otherwise false.</returns>
        /// <exception cref="ArgumentException">Thrown when leaveTypeId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when leave type is in use.</exception>
        Task<bool> DeleteLeaveTypeAsync(int leaveTypeId, int deletedBy);

        /// <summary>
        /// Retrieves all leave types for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter leave types.</param>
        /// <returns>A collection of leave types for the specified company.</returns>
        Task<IEnumerable<LeaveTypeDto>> GetByCompanyIdAsync(Guid companyId);
    }
}
