using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// Provides API endpoints for managing employee offboarding tasks.
    /// </summary>
    /// <remarks>
    /// Routes are prefixed with <c>api/[controller]</c>.
    /// 
    /// This controller allows clients to create, retrieve, update, and delete offboarding tasks. It also supports
    /// filtering tasks by employee id, offboarding id, or task status.
    /// </remarks>
    [Obsolete("This controller is deprecated and will be removed in future releases. Please use the NewOffboardingTasksController instead.")]
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public sealed class OffboardingTasksController : ControllerBase
    {
        private readonly IOffboardTaskService _offboardTaskService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="OffboardingTasksController"/> class.
        /// </summary>
        /// <param name="offboardTaskService">Service for employee offboarding tasks.</param>
        /// <param name="user">Accessor for current user information.</param>
        public OffboardingTasksController(IOffboardTaskService offboardTaskService, CurrentUserAccessor user)
        {
            _offboardTaskService = offboardTaskService ?? throw new ArgumentNullException(nameof(offboardTaskService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Creates a new offboarding task.
        /// </summary>
        /// <param name="task">The task details to create.</param>
        /// <returns>The created task if successful.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(OffboardTaskDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] OffboardTaskDto task)
        {
            if (task == null)
                return BadRequest("Task details cannot be null");

            var result = await _offboardTaskService.CreateOffboardTaskAsync(task);
            return result == null ? BadRequest("Could not create task") : Ok(result);
        }

        /// <summary>
        /// Retrieves an offboarding task by its ID.
        /// </summary>
        /// <param name="taskId">The ID of the task to retrieve.</param>
        /// <returns>The task if found; otherwise, NotFound.</returns>
        [HttpGet("{taskId}")]
        [ProducesResponseType(typeof(OffboardTaskDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int taskId)
        {
            var task = await _offboardTaskService.GetOffboardTaskByIdAsync(taskId);
            return task == null ? NotFound() : Ok(task);
        }

        /// <summary>
        /// Retrieves offboarding tasks with optional filtering.
        /// </summary>
        /// <param name="employeeId">Optional employee ID to filter tasks.</param>
        /// <param name="offboardId">Optional offboarding ID to filter tasks.</param>
        /// <param name="status">Optional status to filter tasks.</param>
        /// <returns>List of matching offboarding tasks.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<OffboardTaskDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTasks(
            [FromQuery] int? employeeId,
            [FromQuery] long? offboardId,
            [FromQuery] bool? status)
        {
            var tasks = await _offboardTaskService.GetTasksAsync(employeeId, offboardId, status);
            return Ok(tasks);
        }

        /// <summary>
        /// Updates an existing offboarding task.
        /// </summary>
        /// <param name="taskId">The ID of the task to update.</param>
        /// <param name="task">The updated task details.</param>
        /// <returns>The updated task if successful.</returns>
        [HttpPut("{taskId}")]
        [ProducesResponseType(typeof(OffboardTaskDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int taskId, [FromBody] OffboardTaskDto task)
        {
            if (task == null)
                return BadRequest("Task details cannot be null");

            if (taskId != task.TaskId)
                return BadRequest("Task ID mismatch");

            var result = await _offboardTaskService.UpdateOffboardTaskAsync(task);
            return result == null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Deletes an offboarding task.
        /// </summary>
        /// <param name="taskId">The ID of the task to delete.</param>
        /// <returns>NoContent if successful; otherwise, NotFound.</returns>
        [HttpDelete("{taskId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int taskId)
        {
            var success = await _offboardTaskService.DeleteOffboardTaskAsync(taskId);
            return success ? NoContent() : NotFound();
        }
    }
}
