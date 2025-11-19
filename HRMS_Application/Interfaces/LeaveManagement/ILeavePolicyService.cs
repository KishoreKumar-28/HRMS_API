using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    /// <summary>
    /// Service interface for managing leave policies in the HR system
    /// </summary>
    public interface ILeavePolicyService
    {
        /// <summary>
        /// Retrieves all leave policies in the system
        /// </summary>
        /// <returns>A collection of leave policies</returns>
        Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync();

        /// <summary>
        /// Retrieves leave policies based on optional filter criteria
        /// </summary>
        /// <param name="companyId">Optional company identifier to filter by</param>
        /// <param name="branchId">Optional branch identifier to filter by</param>
        /// <param name="empTypeId">Optional employee type identifier to filter by</param>
        /// <param name="leaveTypeId">Optional leave type identifier to filter by</param>
        /// <param name="gradeId">Optional employee grade identifier to filter by</param>
        /// <returns>A filtered collection of leave policies</returns>
        Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(Guid? companyId = null, int? branchId = null, int? empTypeId = null, int? leaveTypeId = null, long? gradeId = null);

        /// <summary>
        /// Retrieves a specific leave policy by its identifier
        /// </summary>
        /// <param name="leavePolicyId">The unique identifier of the leave policy</param>
        /// <returns>The leave policy if found, null otherwise</returns>
        Task<LeavePolicyDto> GetLeavePolicyByIdAsync(long leavePolicyId);

        /// <summary>
        /// Creates a new leave policy in the system
        /// </summary>
        /// <param name="leavePolicyDto">The leave policy data to create</param>
        /// <returns>The created leave policy with updated information</returns>
        Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);

        /// <summary>
        /// Updates an existing leave policy in the system
        /// </summary>
        /// <param name="leavePolicyDto">The leave policy data with updated information</param>
        /// <returns>The updated leave policy</returns>
        Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);

        /// <summary>
        /// Deletes a leave policy from the system
        /// </summary>
        /// <param name="leavePolicyId">The unique identifier of the leave policy to delete</param>
        /// <param name="deletedBy">The identifier of the user performing the deletion</param>
        /// <returns>True if deletion was successful, otherwise false</returns>
        Task<bool> DeleteLeavePolicyAsync(long leavePolicyId, int deletedBy);
    }
}