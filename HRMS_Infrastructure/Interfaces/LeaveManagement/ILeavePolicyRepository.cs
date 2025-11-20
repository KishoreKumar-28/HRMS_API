using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    /// <summary>
    /// Repository interface for managing leave policies.
    /// </summary>
    public interface ILeavePolicyRepository
    {
        /// <summary>
        /// Retrieves all leave policies.
        /// </summary>
        /// <returns>A collection of all <see cref="LeavePolicyDto"/> objects.</returns>
        Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync();

        /// <summary>
        /// Retrieves leave policies filtered by optional parameters.
        /// </summary>
        /// <param name="companyId">Optional company identifier.</param>
        /// <param name="branchId">Optional branch identifier.</param>
        /// <param name="empTypeId">Optional employee type identifier.</param>
        /// <param name="leaveTypeId">Optional leave type identifier.</param>
        /// <param name="employeeGradeId">Optional employee grade identifier.</param>
        /// <returns>A collection of <see cref="LeavePolicyDto"/> objects matching the filters.</returns>
        Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(Guid? companyId = null, int? branchId = null, int? empTypeId = null, int? leaveTypeId = null, long? employeeGradeId = null);

        /// <summary>
        /// Retrieves a leave policy by its unique identifier.
        /// </summary>
        /// <param name="leavePolicyId">The unique identifier of the leave policy.</param>
        /// <returns>The <see cref="LeavePolicyDto"/> object if found; otherwise, null.</returns>
        Task<LeavePolicyDto> GetLeavePolicyByIdAsync(long leavePolicyId);

        /// <summary>
        /// Creates a new leave policy.
        /// </summary>
        /// <param name="leavePolicyDto">The leave policy data transfer object to create.</param>
        /// <returns>The created <see cref="LeavePolicyDto"/> object.</returns>
        Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);

        /// <summary>
        /// Updates an existing leave policy.
        /// </summary>
        /// <param name="leavePolicyDto">The leave policy data transfer object to update.</param>
        /// <returns>The updated <see cref="LeavePolicyDto"/> object.</returns>
        Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);

        /// <summary>
        /// Deletes a leave policy by its unique identifier.
        /// </summary>
        /// <param name="leavePolicyId">The unique identifier of the leave policy to delete.</param>
        /// <param name="deletedBy">The user ID of the person performing the deletion.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        Task<bool> DeleteLeavePolicyAsync(long leavePolicyId, int deletedBy);

        /// <summary>
        /// Determines whether a leave policy is currently in use by any active leave transactions for employees that belong to the same company and grade and whose leave dates overlap with the policy period.
        /// </summary>
        /// <param name="leavePolicyId">The leave policy id to check.</param>
        /// <returns>True if the policy is in use; otherwise false.</returns>
        Task<bool> IsLeavePolicyInUseAsync(long leavePolicyId);
    }
}
