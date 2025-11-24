using HRMS_Domain.Models.DTOs.Masters;

namespace HRMS_Application.Interfaces.Masters
{
    /// <summary>
    /// Service for managing employee grades in the HRMS system.
    /// </summary>
    public interface IEmployeeGradeService
    {
        /// <summary>
        /// Retrieves all active employee grades.
        /// </summary>
        /// <returns>A collection of employee grades ordered by creation date.</returns>
        Task<IEnumerable<EmployeeGradeDto>> GetAllEmployeeGradesAsync();

        /// <summary>
        /// Retrieves a specific employee grade by its ID.
        /// </summary>
        /// <param name="employeeGradeId">The ID of the employee grade to retrieve.</param>
        /// <returns>The employee grade with the specified ID if found.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeGradeId is invalid.</exception>
        Task<EmployeeGradeDto> GetEmployeeGradeAsync(long? employeeGradeId = null);

        /// <summary>
        /// Creates a new employee grade.
        /// </summary>
        /// <param name="employeeGradeDto">The employee grade data to create.</param>
        /// <returns>The newly created employee grade.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeGradeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when employee grade name is empty or already exists.</exception>
        Task<EmployeeGradeDto> CreateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto);

        /// <summary>
        /// Updates an existing employee grade.
        /// </summary>
        /// <param name="employeeGradeDto">The employee grade data with updated values.</param>
        /// <returns>The updated employee grade.</returns>
        /// <exception cref="ArgumentNullException">Thrown when employeeGradeDto is null.</exception>
        /// <exception cref="ArgumentException">Thrown when employee grade name is empty or already exists.</exception>
        Task<EmployeeGradeDto> UpdateEmployeeGradeAsync(EmployeeGradeDto employeeGradeDto);

        /// <summary>
        /// Deletes an employee grade by its ID.
        /// </summary>
        /// <param name="employeeGradeId">The ID of the employee grade to delete.</param>
        /// <param name="deletedBy">The ID of the user performing the deletion.</param>
        /// <returns>True if deletion was successful, otherwise false.</returns>
        /// <exception cref="ArgumentException">Thrown when employeeGradeId is invalid.</exception>
        /// <exception cref="InvalidOperationException">Thrown when employee grade is in use.</exception>
        Task<bool> DeleteEmployeeGradeAsync(int employeeGradeId, int deletedBy);

        /// <summary>
        /// Retrieves all employee grades for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter employee grades.</param>
        /// <returns>A collection of employee grades for the specified company.</returns>
        Task<IEnumerable<EmployeeGradeDto>> GetByCompanyIdAsync(Guid companyId);
    }
}
