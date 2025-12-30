using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Service for managing offboard exit types in the HRMS system.
    /// </summary>
    public interface IOffboardExitTypeService
    {
        /// <summary>
        /// Retrieves all active offboard exit types.
        /// </summary>
        /// <returns>A collection of exit types ordered by creation date.</returns>
        Task<IEnumerable<OffboardExitTypeDto>> GetAllOffboardExitTypesAsync();

        /// <summary>
        /// Retrieves a specific offboard exit type by its ID.
        /// </summary>
        /// <param name="exitTypeId">The ID of the exit type to retrieve.</param>
        /// <returns>The exit type with the specified ID if found.</returns>
        /// <exception cref="ArgumentException">Thrown when exitTypeId is invalid.</exception>
        Task<OffboardExitTypeDto> GetOffboardExitTypeAsync(int exitTypeId);

        /// <summary>
        /// Creates a new offboard exit type.
        /// </summary>
        /// <param name="exitTypeDto">The exit type data to create.</param>
        /// <returns>The newly created exit type.</returns>
        /// <exception cref="ArgumentNullException">Thrown when exitTypeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when exit type name is empty or already exists.</exception>
        Task<OffboardExitTypeDto> CreateOffboardExitTypeAsync(OffboardExitTypeDto exitTypeDto);

        /// <summary>
        /// Updates an existing offboard exit type.
        /// </summary>
        /// <param name="exitTypeDto">The exit type data with updated values.</param>
        /// <returns>The updated exit type.</returns>
        /// <exception cref="ArgumentNullException">Thrown when exitTypeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when exit type name is empty or already exists.</exception>
        Task<OffboardExitTypeDto> UpdateOffboardExitTypeAsync(OffboardExitTypeDto exitTypeDto);

        /// <summary>
        /// Deletes an offboard exit type by its ID.
        /// </summary>
        /// <param name="exitTypeId">The ID of the exit type to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, otherwise false.</returns>
        /// <exception cref="ArgumentException">Thrown when exitTypeId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when exit type is in use.</exception>
        Task<bool> DeleteOffboardExitTypeAsync(int exitTypeId, int deletedBy);

        /// <summary>
        /// Retrieves all offboard exit types for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter exit types.</param>
        /// <returns>A collection of exit types for the specified company.</returns>
        Task<IEnumerable<OffboardExitTypeDto>> GetByCompanyIdAsync(Guid companyId);

        /// <summary>
        /// Retrieves all offboard exit types with their associated reasons.
        /// </summary>
        /// <param name="companyId">Optional company ID to filter exit types. If null, returns all.</param>
        /// <returns>A collection of exit types with their associated reasons.</returns>
        Task<IEnumerable<OffboardExitTypeWithReasonsDto>> GetExitTypesWithReasonsAsync(Guid? companyId = null);
    }
}
