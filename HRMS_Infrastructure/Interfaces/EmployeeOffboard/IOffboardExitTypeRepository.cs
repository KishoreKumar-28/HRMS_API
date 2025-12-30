using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboard
{
    /// <summary>
    /// Defines a contract for managing offboard exit type data within a repository.
    /// </summary>
    public interface IOffboardExitTypeRepository
    {
        /// <summary>
        /// Gets all offboard exit types.
        /// </summary>
        /// <returns>A collection of offboard exit type DTOs.</returns>
        Task<IEnumerable<OffboardExitTypeDto>> GetAllOffboardExitTypesAsync();

        /// <summary>
        /// Gets a specific offboard exit type by ID.
        /// </summary>
        /// <param name="exitTypeId">The ID of the exit type to retrieve.</param>
        /// <returns>The requested exit type DTO if found.</returns>
        /// <exception cref="ArgumentException">Thrown when exitTypeId is invalid.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no exit type with the specified ID exists.</exception>
        Task<OffboardExitTypeDto> GetOffboardExitTypeAsync(int exitTypeId);

        /// <summary>
        /// Creates a new offboard exit type.
        /// </summary>
        /// <param name="exitTypeDto">Data for the exit type to create.</param>
        /// <returns>The newly created exit type entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when exitTypeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when required data is missing.</exception>
        /// <exception cref="InvalidOperationException">Thrown when creation fails.</exception>
        Task<OffboardExitTypeDto> CreateOffboardExitTypeAsync(OffboardExitTypeDto exitTypeDto);

        /// <summary>
        /// Updates an existing offboard exit type.
        /// </summary>
        /// <param name="exitTypeDto">Data with updated values.</param>
        /// <returns>The updated exit type entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when exitTypeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when required data is missing or invalid.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no exit type with the specified ID exists.</exception>
        /// <exception cref="InvalidOperationException">Thrown when update fails.</exception>
        Task<OffboardExitTypeDto> UpdateOffboardExitTypeAsync(OffboardExitTypeDto exitTypeDto);

        /// <summary>
        /// Deletes (soft delete) an offboard exit type.
        /// </summary>
        /// <param name="exitTypeId">The ID of the exit type to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, false if the exit type was not found.</returns>
        /// <exception cref="ArgumentException">Thrown when exitTypeId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when deletion fails.</exception>
        Task<bool> DeleteOffboardExitTypeAsync(int exitTypeId, int deletedBy);

        /// <summary>
        /// Asynchronously determines whether the specified exit type is currently in use.
        /// </summary>
        /// <param name="exitTypeId">The unique identifier of the exit type to check for usage.</param>
        /// <param name="ct">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> if the exit
        /// type is in use; otherwise, <see langword="false"/>.</returns>
        Task<bool> IsOffboardExitTypeInUseAsync(int exitTypeId, CancellationToken ct = default);

        /// <summary>
        /// Gets all offboard exit types with their associated reasons.
        /// </summary>
        /// <param name="companyId">Optional company ID to filter exit types. If null, returns all.</param>
        /// <returns>A collection of exit types with their associated reasons.</returns>
        Task<IEnumerable<OffboardExitTypeWithReasonsDto>> GetExitTypesWithReasonsAsync(Guid? companyId = null);
    }
}
