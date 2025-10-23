using HRMS_Domain.Models.DTOs.Masters;

namespace HRMS_Application.Interfaces.Masters
{
    /// <summary>
    /// Service interface for managing marital status in the HRMS system.
    /// </summary>
    public interface IMaritalStatusMasterService
    {
        /// <summary>
        /// Retrieves all active marital statuses, ordered by creation date descending.
        /// </summary>
        /// <returns>A collection of active marital statuses.</returns>
        Task<IEnumerable<MaritalStatusMasterDto>> GetAllMaritalStatusesAsync();

        /// <summary>
        /// Retrieves a marital status by its unique identifier.
        /// </summary>
        /// <param name="maritalStatusId">The unique identifier of the marital status.</param>
        /// <returns>The marital status if found; otherwise, null.</returns>
        /// <exception cref="ArgumentException">Thrown when maritalStatusId is null or invalid.</exception>
        Task<MaritalStatusMasterDto> GetMaritalStatusByIdAsync(int? maritalStatusId = null);

        /// <summary>
        /// Creates a new marital status.
        /// </summary>
        /// <param name="maritalStatusDto">The marital status data to create.</param>
        /// <returns>The newly created marital status.</returns>
        /// <exception cref="ArgumentNullException">Thrown when maritalStatusDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when marital status name or short code already exists.</exception>
        Task<MaritalStatusMasterDto> CreateMaritalStatusAsync(MaritalStatusMasterDto maritalStatusDto);

        /// <summary>
        /// Updates an existing marital status.
        /// </summary>
        /// <param name="maritalStatusDto">The marital status data with updated values.</param>
        /// <returns>The updated marital status.</returns>
        /// <exception cref="ArgumentNullException">Thrown when maritalStatusDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when marital status name or short code already exists.</exception>
        Task<MaritalStatusMasterDto> UpdateMaritalStatusAsync(MaritalStatusMasterDto maritalStatusDto);

        /// <summary>
        /// Deletes a marital status by its unique identifier.
        /// </summary>
        /// <param name="maritalStatusId">The unique identifier of the marital status to delete.</param>
        /// <param name="deletedBy">The user ID performing the deletion.</param>
        /// <returns>True if deletion was successful; otherwise, false.</returns>
        /// <exception cref="ArgumentException">Thrown when maritalStatusId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the marital status is in use and cannot be deleted.</exception>
        Task<bool> DeleteMaritalStatusAsync(int maritalStatusId, int deletedBy);
    }
}
