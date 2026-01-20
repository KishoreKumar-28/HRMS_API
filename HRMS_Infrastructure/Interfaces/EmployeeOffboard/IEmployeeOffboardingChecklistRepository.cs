using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Provides persistence operations for employee offboarding checklist items.
    /// </summary>
    public interface IEmployeeOffboardingChecklistRepository
    {
        /// <summary>
        /// Gets a checklist item by its identifier.
        /// </summary>
        /// <param name="checklistId">Checklist identifier.</param>
        /// <returns>The checklist item.</returns>
        Task<EmployeeOffboardingChecklistDto> GetByIdAsync(long checklistId);

        /// <summary>
        /// Gets checklist items by employee clearance id.
        /// </summary>
        /// <param name="employeeClearanceId">Optional employee clearance identifier.</param>
        /// <returns>A collection of checklist items.</returns>
        Task<IEnumerable<EmployeeOffboardingChecklistDto>> GetAllAsync(long? employeeClearanceId);

        /// <summary>
        /// Creates a new checklist item.
        /// </summary>
        /// <param name="employeeOffboardingChecklistDto">Checklist payload.</param>
        /// <returns>The created checklist item.</returns>
        Task<EmployeeOffboardingChecklistDto> CreateAsync(EmployeeOffboardingChecklistDto employeeOffboardingChecklistDto);

        /// <summary>
        /// Updates an existing checklist item.
        /// </summary>
        /// <param name="employeeOffboardingChecklistDto">Checklist payload.</param>
        /// <returns>The updated checklist item.</returns>
        Task<EmployeeOffboardingChecklistDto> UpdateAsync(EmployeeOffboardingChecklistDto employeeOffboardingChecklistDto);

        /// <summary>
        /// Deletes (soft-deletes) a checklist item.
        /// </summary>
        /// <param name="checklistId">Checklist identifier.</param>
        /// <param name="deletedBy">User id performing the operation.</param>
        /// <returns><c>true</c> if deleted; otherwise <c>false</c>.</returns>
        Task<bool> DeleteAsync(long checklistId, int deletedBy);
    }
}
