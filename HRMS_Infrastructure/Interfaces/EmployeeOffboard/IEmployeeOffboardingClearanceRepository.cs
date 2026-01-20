using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Provides persistence operations for employee offboarding clearance records.
    /// </summary>
    public interface IEmployeeOffboardingClearanceRepository
    {
        /// <summary>
        /// Gets a clearance record by its identifier.
        /// </summary>
        /// <param name="employeeClearanceId">Employee clearance identifier.</param>
        /// <returns>The clearance record.</returns>
        Task<EmployeeOffboardingClearanceDto> GetByIdAsync(long employeeClearanceId);

        /// <summary>
        /// Gets clearance records for an offboarding record.
        /// </summary>
        /// <param name="offboardId">Optional offboarding identifier filter.</param>
        /// <returns>A collection of clearance records.</returns>
        Task<IEnumerable<EmployeeOffboardingClearanceDto>> GetAllAsync(long? offboardId);

        /// <summary>
        /// Creates a new clearance record.
        /// </summary>
        /// <param name="employeeOffboardingClearanceDto">Clearance payload.</param>
        /// <returns>The created clearance record.</returns>
        Task<EmployeeOffboardingClearanceDto> CreateAsync(EmployeeOffboardingClearanceDto employeeOffboardingClearanceDto);

        /// <summary>
        /// Updates an existing clearance record.
        /// </summary>
        /// <param name="employeeOffboardingClearanceDto">Clearance payload.</param>
        /// <returns>The updated clearance record.</returns>
        Task<EmployeeOffboardingClearanceDto> UpdateAsync(EmployeeOffboardingClearanceDto employeeOffboardingClearanceDto);

        /// <summary>
        /// Deletes (soft-deletes) a clearance record.
        /// </summary>
        /// <param name="employeeClearanceId">Employee clearance identifier.</param>
        /// <param name="deletedBy">User id performing the operation.</param>
        /// <returns><c>true</c> if deleted; otherwise <c>false</c>.</returns>
        Task<bool> DeleteAsync(long employeeClearanceId, int deletedBy);
    }
}
