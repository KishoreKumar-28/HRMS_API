using HRMS_Domain.Models.DTOs.WFHManagement;

namespace HRMS_Application.Interfaces.WFHManagement
{
    /// <summary>
    /// Service interface for managing WFH policies in the HR system
    /// </summary>
    public interface IWfhPolicyService
    {
        /// <summary>
        /// Retrieves all WFH policies in the system
        /// </summary>
        /// <returns>A collection of WFH policies</returns>
        Task<IEnumerable<WfhPolicyDto>> GetAllWfhPolicyAsync();

        /// <summary>
        /// Retrieves WFH policies based on optional filter criteria
        /// </summary>
        /// <param name="companyId">Optional company identifier to filter by</param>
        /// <param name="branchId">Optional branch identifier to filter by</param>
        /// <param name="empTypeId">Optional employee type identifier to filter by</param>
        /// <param name="employeeGradeId">Optional employee grade identifier to filter by</param>
        /// <returns>A filtered collection of WFH policies</returns>
        Task<IEnumerable<WfhPolicyDto>> GetWfhPolicyAsync(Guid? companyId = null, int? branchId = null, int? empTypeId = null, int? employeeGradeId = null);

        /// <summary>
        /// Retrieves a specific WFH policy by its identifier
        /// </summary>
        /// <param name="wfhPolicyId">The unique identifier of the WFH policy</param>
        /// <returns>The WFH policy if found, null otherwise</returns>
        Task<WfhPolicyDto> GetWfhPolicyByIdAsync(long wfhPolicyId);

        /// <summary>
        /// Creates a new WFH policy in the system
        /// </summary>
        /// <param name="wfhPolicyDto">The WFH policy data to create</param>
        /// <returns>The created WFH policy with updated information</returns>
        Task<WfhPolicyDto> CreateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto);

        /// <summary>
        /// Updates an existing WFH policy in the system
        /// </summary>
        /// <param name="wfhPolicyDto">The WFH policy data with updated information</param>
        /// <returns>The updated WFH policy</returns>
        Task<WfhPolicyDto> UpdateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto);

        /// <summary>
        /// Deletes a WFH policy from the system
        /// </summary>
        /// <param name="wfhPolicyId">The unique identifier of the WFH policy to delete</param>
        /// <param name="deletedBy">The identifier of the user performing the deletion</param>
        /// <returns>True if deletion was successful, otherwise false</returns>
        Task<bool> DeleteWfhPolicyAsync(long wfhPolicyId, int deletedBy);
    }
}
