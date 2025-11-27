using HRMS_Domain.Models.DTOs.Masters;

namespace HRMS_Application.Interfaces.Masters
{
    /// <summary>
    /// Service for managing employee bands in the HRMS system.
    /// </summary>
    public interface IEmployeeBandService
    {
        /// <summary>
        /// Retrieves all active employee bands.
        /// </summary>
        /// <returns>A collection of employee bands ordered by creation date.</returns>
        Task<IEnumerable<EmployeeBandDto>> GetAllEmployeeBandsAsync();

        /// <summary>
        /// Retrieves a specific employee band by its ID.
        /// </summary>
        /// <param name="employeeBandId">The ID of the employee band to retrieve.</param>
        /// <returns>The employee band with the specified ID if found.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeBandId is invalid.</exception>
        Task<EmployeeBandDto> GetEmployeeBandAsync(long? employeeBandId = null);

        /// <summary>
        /// Creates a new employee band.
        /// </summary>
        /// <param name="employeeBandDto">The employee band data to create.</param>
        /// <returns>The newly created employee band.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeBandDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when employee band name is empty or already exists.</exception>
        Task<EmployeeBandDto> CreateEmployeeBandAsync(EmployeeBandDto employeeBandDto);

        /// <summary>
        /// Updates an existing employee band.
        /// </summary>
        /// <param name="employeeBandDto">The employee band data with updated values.</param>
        /// <returns>The updated employee band.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeBandDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when employee band name is empty or already exists.</exception>
        Task<EmployeeBandDto> UpdateEmployeeBandAsync(EmployeeBandDto employeeBandDto);

        /// <summary>
        /// Deletes an employee band by its ID.
        /// </summary>
        /// <param name="employeeBandId">The ID of the employee band to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, otherwise false.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeBandId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when employee band is in use.</exception>
        Task<bool> DeleteEmployeeBandAsync(int employeeBandId, int deletedBy);

        /// <summary>
        /// Retrieves all employee bands for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter employee bands.</param>
        /// <returns>A collection of employee bands for the specified company.</returns>
        Task<IEnumerable<EmployeeBandDto>> GetByCompanyIdAsync(Guid companyId);
    }
}
