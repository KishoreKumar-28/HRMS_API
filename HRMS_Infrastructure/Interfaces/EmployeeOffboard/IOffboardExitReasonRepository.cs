using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboard
{
    /// <summary>
    /// Defines a contract for managing offboard exit reason data within a repository.
    /// </summary>
    public interface IOffboardExitReasonRepository
    {
        /// <summary>
        /// Gets all offboard exit reasons.
        /// </summary>
        /// <returns>A collection of offboard exit reason DTOs.</returns>
        Task<IEnumerable<OffboardExitReasonDto>> GetAllOffboardExitReasonsAsync();

        /// <summary>
        /// Gets a specific offboard exit reason by ID.
        /// </summary>
        /// <param name="exitReasonId">The ID of the exit reason to retrieve.</param>
        /// <returns>The requested exit reason DTO if found.</returns>
        /// <exception cref="ArgumentException">Thrown when exitReasonId is invalid.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no exit reason with the specified ID exists.</exception>
        Task<OffboardExitReasonDto> GetOffboardExitReasonAsync(int exitReasonId);

        /// <summary>
        /// Creates a new offboard exit reason.
        /// </summary>
        /// <param name="exitReasonDto">Data for the exit reason to create.</param>
        /// <returns>The newly created exit reason entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when exitReasonDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when required data is missing.</exception>
        /// <exception cref="InvalidOperationException">Thrown when creation fails.</exception>
        Task<OffboardExitReasonDto> CreateOffboardExitReasonAsync(OffboardExitReasonDto exitReasonDto);

        /// <summary>
        /// Updates an existing offboard exit reason.
        /// </summary>
        /// <param name="exitReasonDto">Data with updated values.</param>
        /// <returns>The updated exit reason entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when exitReasonDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when required data is missing or invalid.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no exit reason with the specified ID exists.</exception>
        /// <exception cref="InvalidOperationException">Thrown when update fails.</exception>
        Task<OffboardExitReasonDto> UpdateOffboardExitReasonAsync(OffboardExitReasonDto exitReasonDto);

        /// <summary>
        /// Deletes (soft delete) an offboard exit reason.
        /// </summary>
        /// <param name="exitReasonId">The ID of the exit reason to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, false if the exit reason was not found.</returns>
        /// <exception cref="ArgumentException">Thrown when exitReasonId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when deletion fails.</exception>
        Task<bool> DeleteOffboardExitReasonAsync(int exitReasonId, int deletedBy);

        /// <summary>
        /// Asynchronously determines whether the specified exit reason is currently in use.
        /// </summary>
        /// <param name="exitReasonId">The unique identifier of the exit reason to check for usage.</param>
        /// <param name="ct">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> if the exit
        /// reason is in use; otherwise, <see langword="false"/>.</returns>
        Task<bool> IsOffboardExitReasonInUseAsync(int exitReasonId, CancellationToken ct = default);

        /// <summary>
        /// Gets all exit reasons for a specific exit type.
        /// </summary>
        /// <param name="exitTypeId">The exit type ID to filter reasons.</param>
        /// <returns>A collection of exit reason DTOs for the specified exit type.</returns>
        Task<IEnumerable<OffboardExitReasonDto>> GetByExitTypeIdAsync(int exitTypeId);
    }
}
