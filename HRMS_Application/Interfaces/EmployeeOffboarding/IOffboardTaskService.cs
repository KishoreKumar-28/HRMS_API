
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Provides application-level operations for offboarding tasks.
    /// </summary>
    public interface IOffboardTaskService
    {
        /// <summary>
        /// Creates a new offboarding task.
        /// </summary>
        /// <param name="task">Task payload.</param>
        /// <returns>The created task.</returns>
        Task<OffboardTaskDto> CreateOffboardTaskAsync(OffboardTaskDto task);

        /// <summary>
        /// Gets an offboarding task by its identifier.
        /// </summary>
        /// <param name="taskId">Task identifier.</param>
        /// <returns>The task.</returns>
        Task<OffboardTaskDto> GetOffboardTaskByIdAsync(int taskId);

        /// <summary>
        /// Updates an existing offboarding task.
        /// </summary>
        /// <param name="task">Task payload.</param>
        /// <returns>The updated task.</returns>
        Task<OffboardTaskDto> UpdateOffboardTaskAsync(OffboardTaskDto task);

        /// <summary>
        /// Deletes (soft-deletes) an offboarding task.
        /// </summary>
        /// <param name="taskId">Task identifier.</param>
        /// <returns><c>true</c> if deleted; otherwise <c>false</c>.</returns>
        Task<bool> DeleteOffboardTaskAsync(int taskId);

        /// <summary>
        /// Gets tasks with optional filtering.
        /// </summary>
        /// <param name="employeeId">Optional employee id filter.</param>
        /// <param name="offboardId">Optional offboarding id filter.</param>
        /// <param name="status">Optional completion status filter.</param>
        /// <returns>A collection of tasks.</returns>
        Task<IEnumerable<OffboardTaskDto>> GetTasksAsync(int? employeeId = null, long? offboardId = null, bool? status = null);
    }
}

