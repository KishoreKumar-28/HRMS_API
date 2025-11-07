using HRMS_Domain.Models.DTOs.Masters;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Masters
{
    /// <summary>
    /// Service for managing employee types in the HRMS system.
    /// </summary>
    public interface IEmployeeTypeService
    {
        /// <summary>
        /// Retrieves all active employee types.
        /// </summary>
        /// <returns>A collection of employee types ordered by creation date.</returns>
        Task<IEnumerable<EmployeeTypeDto>> GetAllEmployeeTypesAsync();

        /// <summary>
        /// Retrieves a specific employee type by its ID.
        /// </summary>
        /// <param name="employeeTypeId">The ID of the employee type to retrieve.</param>
        /// <returns>The employee type with the specified ID if found.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeTypeId is invalid.</exception>
        Task<EmployeeTypeDto> GetEmployeeTypeAsync(int? employeeTypeId = null);

        /// <summary>
        /// Creates a new employee type.
        /// </summary>
        /// <param name="employeeTypeDto">The employee type data to create.</param>
        /// <returns>The newly created employee type.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeTypeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when employee type name is empty or already exists.</exception>
        Task<EmployeeTypeDto> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto);

        /// <summary>
        /// Updates an existing employee type.
        /// </summary>
        /// <param name="employeeTypeDto">The employee type data with updated values.</param>
        /// <returns>The updated employee type.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeTypeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when employee type name is empty or already exists.</exception>
        Task<EmployeeTypeDto> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto);

        /// <summary>
        /// Deletes an employee type by its ID.
        /// </summary>
        /// <param name="employeeTypeId">The ID of the employee type to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, otherwise false.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeTypeId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when employee type is in use.</exception>
        Task<bool> DeleteEmployeeTypeAsync(int employeeTypeId, int deletedBy);

        /// <summary>
        /// Retrieves all employee types for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter employee types.</param>
        /// <returns>A collection of employee types for the specified company.</returns>
        Task<IEnumerable<EmployeeTypeDto>> GetByCompanyIdAsync(Guid companyId);
    }
}
