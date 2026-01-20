using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Provides persistence operations for employee notice period configurations.
    /// </summary>
    public interface INoticePeriodRepository
    {
        /// <summary>
        /// Gets all configured notice periods.
        /// </summary>
        /// <returns>A collection of notice period configurations.</returns>
        Task<IEnumerable<EmployeeNoticePeriodDto>> GetAllEmployeeNoticePeriodsAsync();

        /// <summary>
        /// Gets a notice period configuration by employee type id (or a specific notice id).
        /// </summary>
        /// <param name="empTypeId">Employee type identifier.</param>
        /// <param name="empNoticeId">Optional notice period identifier.</param>
        /// <returns>The matching notice period configuration.</returns>
        Task<EmployeeNoticePeriodDto> GetEmployeeNoticePeriodAsync(int empTypeId, int? empNoticeId = null);

        /// <summary>
        /// Creates a new notice period configuration.
        /// </summary>
        /// <param name="employeeNoticePeriodDto">Notice period payload.</param>
        /// <returns>The created notice period configuration.</returns>
        Task<EmployeeNoticePeriodDto> CreateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto);

        /// <summary>
        /// Updates an existing notice period configuration.
        /// </summary>
        /// <param name="employeeNoticePeriodDto">Notice period payload.</param>
        /// <returns>The updated notice period configuration.</returns>
        Task<EmployeeNoticePeriodDto> UpdateEmployeeNoticePeriodAsync(EmployeeNoticePeriodDto employeeNoticePeriodDto);

        /// <summary>
        /// Deletes (soft-deletes) a notice period configuration.
        /// </summary>
        /// <param name="empNoticeId">Notice period identifier.</param>
        /// <param name="deletedBy">User id performing the delete.</param>
        /// <returns><c>true</c> if deleted; otherwise <c>false</c>.</returns>
        Task<bool> DeleteEmployeeNoticePeriodAsync(int empNoticeId, int deletedBy);
    }
}
