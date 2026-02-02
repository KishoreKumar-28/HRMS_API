using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Provides application-level operations for employee offboarding (resignation) workflows.
    /// </summary>
    public interface IOffboardService
    {
        /// <summary>
        /// Initiates a resignation request for an employee.
        /// </summary>
        /// <param name="request">Resignation request payload.</param>
        /// <param name="createdBy">User id initiating the request.</param>
        /// <returns>The created offboarding record.</returns>
        Task<EmployeeOffboardDto?> InitiateResignationAsync(InitiateResignationRequestDto request, int createdBy);

        /// <summary>
        /// Gets offboarding records with optional filtering (legacy, non-paginated).
        /// </summary>
        Task<IEnumerable<EmployeeOffboardDto>> GetOffboardingsAsync(int? empId, string? state);

        /// <summary>
        /// Gets paginated offboarding history with advanced filters.
        /// </summary>
        /// <param name="filter">Filter and pagination parameters.</param>
        /// <returns>Paged result of offboarding records.</returns>
        Task<PagedResult<EmployeeOffboardDto>> GetOffboardingsHistoryAsync(EmployeeOffboardHistoryFilterDto filter);

        /// <summary>
        /// Gets an offboarding record by its identifier.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <returns>The offboarding record.</returns>
        Task<EmployeeOffboardDto?> GetByIdAsync(long offboardId);

        /// <summary>
        /// Withdraws an active resignation request.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <param name="empId">Employee identifier for self-withdraw validation.</param>
        /// <param name="reason">Reason for revoking the resignation.</param>
        /// <returns><c>true</c> if the resignation was withdrawn; otherwise <c>false</c>.</returns>
        Task<bool> RevokeResignationAsync(long offboardId, int empId, string? reason);

        /// <summary>
        /// Updates an existing offboarding record.
        /// </summary>
        /// <param name="request">Offboarding payload.</param>
        /// <param name="updatedBy">User id performing the update.</param>
        /// <returns>The updated offboarding record.</returns>
        Task<EmployeeOffboardDto?> UpdateOffboardingAsync(EmployeeOffboardDto request, int updatedBy);

        /// <summary>
        /// Updates the last working day for an offboarding record.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <param name="employmentEndDate">New employment end date.</param>
        /// <param name="changedBy">User id performing the update.</param>
        /// <returns>The updated offboarding record.</returns>
        Task<EmployeeOffboardDto?> UpdateLastWorkingDayAsync(long offboardId, DateOnly employmentEndDate, int changedBy);

        /// <summary>
        /// Gets offboarding info summary including employee details, reporting manager, relieving countdown, and clearance progress.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <returns>Offboarding info summary.</returns>
        Task<OffboardingInfoDto?> GetOffboardingInfoAsync(long offboardId);

        /// <summary>
        /// Gets the process timeline for an offboarding record showing all steps and their status.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <returns>Timeline response with all process steps and their current status.</returns>
        Task<OffboardingTimelineResponse?> GetProcessTimelineAsync(long offboardId);

        /// <summary>
        /// Gets full resignation/offboarding details including approvals, clearances and exit interview responses.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        Task<ResignationDetailsDto?> GetResignationDetailsAsync(long offboardId);

        /// <summary>
        /// Initiates a termination request for an employee (HR/Admin only).
        /// </summary>
        /// <param name="request">Termination request payload.</param>
        /// <param name="createdBy">User id initiating the request.</param>
        /// <returns>The created offboarding record.</returns>
        Task<EmployeeOffboardDto?> InitiateTerminationAsync(InitiateTerminationRequestDto request, int createdBy);

        /// <summary>
        /// Gets the termination history for an employee.
        /// </summary>
        /// <returns>A collection of terminated employee records.</returns>
        Task<IEnumerable<EmployeeOffboardDto>> GetTerminationHistoryAsync();
    }
}
