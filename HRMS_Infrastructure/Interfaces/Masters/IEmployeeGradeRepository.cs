using HRMS_Domain.Models.DTOs.Masters;

namespace HRMS_Infrastructure.Interfaces.Masters
{
    /// <summary>
    /// Defines a contract for managing employee grade data within a repository.
    /// </summary>
    public interface IEmployeeGradeRepository
    {
        /// <summary>
        /// Gets all employee grades.
        /// </summary>
        /// <returns>A collection of employee grade DTOs.</returns>
        Task<IEnumerable<EmployeeGradeDto>> GetAllEmployeeGradesAsync();

        /// <summary>
        /// Gets a specific employee grade by ID.
        /// </summary>
        /// <param name="employeeGradeId">The ID of the employee grade to retrieve.</param>
        /// <returns>The requested employee grade DTO if found.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeGradeId is invalid.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no employee grade with the specified ID exists.</exception>
        Task<EmployeeGradeDto> GetEmployeeGradeAsync(long? employeeGradeId = null);

        /// <summary>
        /// Creates a new employee grade.
        /// </summary>
        /// <param name="employeeGradeDto">Data for the employee grade to create.</param>
        /// <returns>The newly created employee grade entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeGradeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when required data is missing.</exception>
        /// <exception cref="InvalidOperationException">Thrown when creation fails.</exception>
        Task<EmployeeGradeDto> CreateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto);

        /// <summary>
        /// Updates an existing employee grade.
        /// </summary>
        /// <param name="employeeGradeDto">Data with updated values.</param>
        /// <returns>The updated employee grade entity.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeGradeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when required data is missing or invalid.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when no employee grade with the specified ID exists.</exception>
        /// <exception cref="InvalidOperationException">Thrown when update fails.</exception>
        Task<EmployeeGradeDto> UpdateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto);

        /// <summary>
        /// Deletes (soft delete) an employee grade.
        /// </summary>
        /// <param name="employeeGradeId">The ID of the employee grade to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, false if the employee grade was not found.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeGradeId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when deletion fails.</exception>
        Task<bool> DeleteEmployeeGradeAsync(int employeeGradeId, int deletedBy);

        /// <summary>
        /// Asynchronously determines whether the specified employee grade is currently assigned to any employee.
        /// </summary>
        /// <param name="employeeGradeId">The unique identifier of the employee grade to check for usage. Must be a valid, existing grade ID.</param>
        /// <param name="ct">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> if the employee
        /// grade is in use; otherwise, <see langword="false"/>.</returns>
        Task<bool> IsEmployeeGradeInUseAsync(int employeeGradeId, CancellationToken ct = default);
    }
}
