using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Provides application-level operations for employee offboarding checklist items.
    /// </summary>
    public interface IEmployeeOffboardingChecklistService
    {
        /// <summary>
        /// Gets checklist items for a specific employee clearance.
        /// </summary>
        /// <param name="employeeClearanceId">The employee clearance identifier.</param>
        /// <returns>A collection of checklist items for the given clearance.</returns>
        Task<IEnumerable<EmployeeOffboardingChecklistDto>> GetByEmployeeClearanceIdAsync(long employeeClearanceId);

        /// <summary>
        /// Gets checklist items for a specific offboarding record.
        /// </summary>
        /// <param name="offboardId">The offboarding identifier.</param>
        /// <returns>A collection of checklist items for the given offboarding record.</returns>
        Task<IEnumerable<EmployeeOffboardingChecklistDto>> GetByOffboardIdAsync(long offboardId);

        /// <summary>
        /// Saves an HR response for a checklist item.
        /// </summary>
        /// <param name="request">The checklist response payload.</param>
        /// <param name="updatedBy">The user id performing the update.</param>
        /// <returns>The updated checklist item.</returns>
        Task<EmployeeOffboardingChecklistDto> SaveChecklistResponseAsync(SaveOffboardingChecklistResponseRequestDto request, int updatedBy);

        /// <summary>
        /// Saves multiple HR responses for checklist items.
        /// </summary>
        /// <param name="request">Bulk checklist response payload.</param>
        /// <param name="updatedBy">The user id performing the update.</param>
        /// <returns>The updated checklist items.</returns>
        Task<IEnumerable<EmployeeOffboardingChecklistDto>> SaveChecklistResponsesAsync(SaveOffboardingChecklistResponsesRequestDto request, int updatedBy);
    }
}
