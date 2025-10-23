using HRMS_Domain.Models.DTOs.Masters;

namespace HRMS_Infrastructure.Interfaces.Masters
{
    /// <summary>
    /// Repository interface for managing marital statuses in the HRMS system.
    /// </summary>
    public interface IMaritalStatusMasterRepository
    {
        /// <summary>
        /// Retrieves all marital statuses.
        /// </summary>
        /// <returns>A collection of marital status DTOs.</returns>
        Task<IEnumerable<MaritalStatusMasterDto>> GetAllMaritalStatusesAsync();

        /// <summary>
        /// Retrieves a marital status by its ID.
        /// </summary>
        /// <param name="maritalStatusId">The ID of the marital status.</param>
        /// <returns>The marital status DTO if found.</returns>
        Task<MaritalStatusMasterDto> GetMaritalStatusAsync(int? maritalStatusId = null);

        /// <summary>
        /// Creates a new marital status.
        /// </summary>
        /// <param name="maritalStatusDto">The marital status DTO to create.</param>
        /// <returns>The created marital status DTO.</returns>
        Task<MaritalStatusMasterDto> CreateMaritalStatusAsync(MaritalStatusMasterDto maritalStatusDto);

        /// <summary>
        /// Updates an existing marital status.
        /// </summary>
        /// <param name="maritalStatusDto">The marital status DTO to update.</param>
        /// <returns>The updated marital status DTO.</returns>
        Task<MaritalStatusMasterDto> UpdateMaritalStatusAsync(MaritalStatusMasterDto maritalStatusDto);

        /// <summary>
        /// Deletes a marital status by its ID.
        /// </summary>
        /// <param name="maritalStatusId">The ID of the marital status to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful; otherwise, false.</returns>
        Task<bool> DeleteMaritalStatusAsync(int maritalStatusId, int deletedBy);
    }
}
