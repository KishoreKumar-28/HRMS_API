using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Service for managing offboard exit reasons in the HRMS system.
    /// </summary>
    public interface IOffboardExitReasonService
    {
        /// <summary>
        /// Retrieves all active offboard exit reasons.
        /// </summary>
        /// <returns>A collection of exit reasons ordered by creation date.</returns>
        Task<IEnumerable<OffboardExitReasonDto>> GetAllOffboardExitReasonsAsync();

        /// <summary>
        /// Retrieves a specific offboard exit reason by its ID.
        /// </summary>
        /// <param name="exitReasonId">The ID of the exit reason to retrieve.</param>
        /// <returns>The exit reason with the specified ID if found.</returns>
        /// <exception cref="ArgumentException">Thrown when exitReasonId is invalid.</exception>
        Task<OffboardExitReasonDto> GetOffboardExitReasonAsync(int exitReasonId);

        /// <summary>
        /// Creates a new offboard exit reason.
        /// </summary>
        /// <param name="exitReasonDto">The exit reason data to create.</param>
        /// <returns>The newly created exit reason.</returns>
        /// <exception cref="ArgumentNullException">Thrown when exitReasonDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when exit reason name is empty or already exists.</exception>
        Task<OffboardExitReasonDto> CreateOffboardExitReasonAsync(OffboardExitReasonDto exitReasonDto);

        /// <summary>
        /// Updates an existing offboard exit reason.
        /// </summary>
        /// <param name="exitReasonDto">The exit reason data with updated values.</param>
        /// <returns>The updated exit reason.</returns>
        /// <exception cref="ArgumentNullException">Thrown when exitReasonDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when exit reason name is empty or already exists.</exception>
        Task<OffboardExitReasonDto> UpdateOffboardExitReasonAsync(OffboardExitReasonDto exitReasonDto);

        /// <summary>
        /// Deletes an offboard exit reason by its ID.
        /// </summary>
        /// <param name="exitReasonId">The ID of the exit reason to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, otherwise false.</returns>
        /// <exception cref="ArgumentException">Thrown when exitReasonId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when exit reason is in use.</exception>
        Task<bool> DeleteOffboardExitReasonAsync(int exitReasonId, int deletedBy);

        /// <summary>
        /// Retrieves all offboard exit reasons for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter exit reasons.</param>
        /// <returns>A collection of exit reasons for the specified company.</returns>
        Task<IEnumerable<OffboardExitReasonDto>> GetByCompanyIdAsync(Guid companyId);

        /// <summary>
        /// Retrieves all offboard exit reasons for a specific exit type.
        /// </summary>
        /// <param name="exitTypeId">The exit type ID to filter reasons.</param>
        /// <returns>A collection of exit reasons for the specified exit type.</returns>
        Task<IEnumerable<OffboardExitReasonDto>> GetByExitTypeIdAsync(int exitTypeId);
    }
}
