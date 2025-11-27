using HRMS_Domain.Models.DTOs.Masters;

namespace HRMS_Infrastructure.Interfaces.Masters
{
    /// <summary>
    /// Defines a contract for managing employee band data within a repository.
    /// </summary>
    public interface IEmployeeBandRepository
    {
        /// <summary>
        /// Gets all employee bands.
        /// </summary>
        /// <returns>A collection of employee band DTOs.</returns>
        Task<IEnumerable<EmployeeBandDto>> GetAllEmployeeBandsAsync();

        /// <summary>
        /// Gets a specific employee band by ID.
        /// </summary>
        /// <param name="employeeBandId">The ID of the employee band to retrieve.</param>
        /// <returns>The requested employee band DTO if found.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeBandId is invalid.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no employee band with the specified ID exists.</exception>
        Task<EmployeeBandDto> GetEmployeeBandAsync(long? employeeBandId = null);

        /// <summary>
        /// Creates a new employee band.
        /// </summary>
        /// <param name="employeeBandDto">Data for the employee band to create.</param>
        /// <returns>The newly created employee band entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeBandDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when required data is missing.</exception>
        /// <exception cref="InvalidOperationException">Thrown when creation fails.</exception>
        Task<EmployeeBandDto> CreateEmployeeBandAsync(EmployeeBandDto employeeBandDto);

        /// <summary>
        /// Updates an existing employee band.
        /// </summary>
        /// <param name="employeeBandDto">Data with updated values.</param>
        /// <returns>The updated employee band entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeBandDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when required data is missing or invalid.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no employee band with the specified ID exists.</exception>
        /// <exception cref="InvalidOperationException">Thrown when update fails.</exception>
        Task<EmployeeBandDto> UpdateEmployeeBandAsync(EmployeeBandDto employeeBandDto);

        /// <summary>
        /// Deletes (soft delete) an employee band.
        /// </summary>
        /// <param name="employeeBandId">The ID of the employee band to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, false if the employee band was not found.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeBandId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when deletion fails.</exception>
        Task<bool> DeleteEmployeeBandAsync(int employeeBandId, int deletedBy);

        /// <summary>
        /// Asynchronously determines whether the specified employee band is currently assigned to any employee.
        /// </summary>
        /// <param name="employeeBandId">The unique identifier of the employee band to check for usage. Must be a valid, existing band ID.</param>
        /// <param name="ct">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> if the employee
        /// band is in use; otherwise, <see langword="false"/>.</returns>
        Task<bool> IsEmployeeBandInUseAsync(int employeeBandId, CancellationToken ct = default);
    }
}
