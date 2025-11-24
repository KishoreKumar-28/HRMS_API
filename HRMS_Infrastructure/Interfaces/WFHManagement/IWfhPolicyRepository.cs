using HRMS_Domain.Models.DTOs.WFHManagement;

namespace HRMS_Infrastructure.Interfaces.WFHManagement
{
    public interface IWfhPolicyRepository
    {
        /// <summary>
        /// Retrieves all work from home policies.
        /// </summary>
        /// <returns>A collection of all <see cref="WfhPolicyDto"/> objects.</returns>
        Task<IEnumerable<WfhPolicyDto>> GetAllWfhPolicyAsync();

        /// <summary>
        /// Retrieves work from home policies filtered by optional parameters.
        /// </summary>
        /// <param name="companyId">Optional company identifier.</param>
        /// <param name="branchId">Optional branch identifier.</param>
        /// <param name="empTypeId">Optional employee type identifier.</param>
        /// <param name="employeeGradeId">Optional employee grade identifier.</param>
        /// <returns>A collection of <see cref="WfhPolicyDto"/> objects matching the filters.</returns>
        Task<IEnumerable<WfhPolicyDto>> GetWfhPolicyAsync(Guid? companyId = null, long? employeeGradeId = null);

        /// <summary>
        /// Retrieves a work from home policy by its unique identifier.
        /// </summary>
        /// <param name="wfhPolicyId">The unique identifier of the work from home policy.</param>
        /// <returns>The <see cref="WfhPolicyDto"/> object if found; otherwise, null.</returns>
        Task<WfhPolicyDto> GetWfhPolicyByIdAsync(long wfhPolicyId);

        /// <summary>
        /// Creates a new work from home policy.
        /// </summary>
        /// <param name="wfhPolicyDto">The work from home policy data transfer object to create.</param>
        /// <returns>The created <see cref="WfhPolicyDto"/> object.</returns>
        Task<WfhPolicyDto> CreateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto);

        /// <summary>
        /// Updates an existing work from home policy.
        /// </summary>
        /// <param name="wfhPolicyDto">The work from home policy data transfer object to update.</param>
        /// <returns>The updated <see cref="WfhPolicyDto"/> object.</returns>
        Task<WfhPolicyDto> UpdateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto);

        /// <summary>
        /// Deletes a work from home policy by its unique identifier.
        /// </summary>
        /// <param name="wfhPolicyId">The unique identifier of the work from home policy to delete.</param>
        /// <param name="deletedBy">The user ID of the person performing the deletion.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        Task<bool> DeleteWfhPolicyAsync(long wfhPolicyId, int deletedBy);

        /// <summary>
        /// Determines whether a WFH policy is currently in use by any active WFH transactions for employees that belong to the same company and grade and whose WFH dates overlap with the policy period.
        /// </summary>
        /// <param name="wfhPolicyId">The WFH policy id to check.</param>
        /// <returns>True if the policy is in use; otherwise false.</returns>
        Task<bool> IsWfhPolicyInUseAsync(long wfhPolicyId);
    }
}
