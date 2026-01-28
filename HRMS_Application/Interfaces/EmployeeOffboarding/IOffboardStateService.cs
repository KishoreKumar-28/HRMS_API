using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Service responsible for updating offboard status and recording state history.
    /// </summary>
    public interface IOffboardStateService
    {
        /// <summary>
        /// Sets offboarding status and records a history entry. Non-fatal on history failures.
        /// </summary>
        Task<EmployeeOffboardDto?> SetOffboardingStatusAsync(long offboardId, string? newStatus, int changedBy, string title, string description);

        /// <summary>
        /// Creates a history entry without modifying the offboard record. Non-fatal on failure.
        /// </summary>
        Task TryCreateHistoryAsync(long offboardId, string? fromStatus, string? toStatus, int changedBy, string title, string description);
    }
}
