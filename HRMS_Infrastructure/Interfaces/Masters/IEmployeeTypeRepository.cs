using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.Masters
{   
    /// <summary>
    /// Repository for accessing and managing employee type data.
    /// </summary>
    public interface IEmployeeTypeRepository
    {
        /// <summary>
        /// Gets all employee types.
        /// </summary>
        /// <returns>A collection of employee type DTOs.</returns>
        Task<IEnumerable<EmployeeTypeDto>> GetAllEmployeeTypesAsync();
        
        /// <summary>
        /// Gets a specific employee type by ID.
        /// </summary>
        /// <param name="employeeTypeId">The ID of the employee type to retrieve.</param>
        /// <returns>The requested employee type DTO if found.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeTypeId is invalid.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no employee type with the specified ID exists.</exception>
        Task<EmployeeTypeDto> GetEmployeeTypeAsync(int? employeeTypeId = null);
        
        /// <summary>
        /// Creates a new employee type.
        /// </summary>
        /// <param name="employeeTypeDto">Data for the employee type to create.</param>
        /// <returns>The newly created employee type entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeTypeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when required data is missing.</exception>
        /// <exception cref="InvalidOperationException">Thrown when creation fails.</exception>
        Task<EmployeeTypeDto> CreateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto);
        
        /// <summary>
        /// Updates an existing employee type.
        /// </summary>
        /// <param name="employeeTypeDto">Data with updated values.</param>
        /// <returns>The updated employee type entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeTypeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when required data is missing or invalid.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no employee type with the specified ID exists.</exception>
        /// <exception cref="InvalidOperationException">Thrown when update fails.</exception>
        Task<EmployeeTypeDto> UpdateEmployeeTypeAsync(EmployeeTypeDto employeeTypeDto);
        
        /// <summary>
        /// Deletes (soft delete) an employee type.
        /// </summary>
        /// <param name="employeeTypeId">The ID of the employee type to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, false if the employee type was not found.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeTypeId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when deletion fails.</exception>
        Task<bool> DeleteEmployeeTypeAsync(int employeeTypeId, int deletedBy);

        Task<bool> IsEmployeeTypeInUseAsync(int employeeTypeId, CancellationToken ct = default);

        Task<bool> IsEmployeeTypeInUseByLeavePoliciesAsync(int employeeTypeId, CancellationToken ct = default);
    }
}
