using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.Masters
{
    /// <summary>
    /// API controller for managing employee grade master data.
    /// </summary>
    /// <remarks>
    /// Requires permission(s):
    /// <list type="bullet">
    /// <item><description><c>GlobalMasters.ManageEmployeeGradeMasters</c> (create/update/delete)</description></item>
    /// </list>
    /// </remarks>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EmployeeGradeMasterController : ControllerBase
    {
        private readonly IEmployeeGradeService _employeeGradeService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeGradeMasterController"/> class.
        /// </summary>
        /// <param name="employeeGradeService">Service for employee grade operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings.</param>
        public EmployeeGradeMasterController(IEmployeeGradeService employeeGradeService, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _employeeGradeService = employeeGradeService ?? throw new ArgumentNullException(nameof(employeeGradeService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Retrieves all employee grades.
        /// </summary>
        /// <returns>A list of employee grades.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of employee grades</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EmployeeGradeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var grades = await _employeeGradeService.GetAllEmployeeGradesAsync();
            return Ok(grades);
        }

        /// <summary>
        /// Retrieves an employee grade by its ID.
        /// </summary>
        /// <param name="id">The ID of the employee grade.</param>
        /// <returns>The employee grade if found; otherwise, 404.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the employee grade with the specified ID</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If employee grade with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(EmployeeGradeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            var grade = await _employeeGradeService.GetEmployeeGradeAsync(id);
            if (grade == null)
                return NotFound(new { message = $"Employee grade with ID {id} not found" });
            return Ok(grade);
        }

        /// <summary>
        /// Creates a new employee grade.
        /// </summary>
        /// <param name="gradeDto">The employee grade data to create.</param>
        /// <returns>The created employee grade.</returns>
        /// <permission>Requires permission to manage employee grade masters.</permission>
        /// <response code="201">Returns the newly created employee grade</response>
        /// <response code="400">If the employee grade data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(EmployeeGradeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] EmployeeGradeDto gradeDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageEmployeeGradeMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (gradeDto == null)
                return BadRequest(new { message = "Employee grade data cannot be null" });

            gradeDto.CreatedBy = _user.UserIdInt();

            var created = await _employeeGradeService.CreateEmployeeGradeAsync(gradeDto);
            if (created == null)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "A problem happened while handling your request." });

            return CreatedAtAction(nameof(GetById), new { id = created.GradeId }, created);
        }

        /// <summary>
        /// Updates an existing employee grade.
        /// </summary>
        /// <param name="id">The ID of the employee grade to update.</param>
        /// <param name="gradeDto">The updated employee grade data.</param>
        /// <returns>The updated employee grade if successful.</returns>
        /// <permission>Requires permission to manage employee grade masters.</permission>
        /// <response code="200">Returns the updated employee grade</response>
        /// <response code="400">If the employee grade data is null or invalid, or if IDs don't match</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If employee grade with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(EmployeeGradeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeGradeDto gradeDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageEmployeeGradeMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (gradeDto == null)
                return BadRequest(new { message = "Employee grade data cannot be null" });

            if (id != gradeDto.GradeId)
                return BadRequest(new { message = "ID in route must match ID in request body" });

            var existing = await _employeeGradeService.GetEmployeeGradeAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Employee grade with ID {id} not found" });

            gradeDto.EditedBy = _user.UserIdInt();

            var updated = await _employeeGradeService.UpdateEmployeeGradeAsync(gradeDto);

            return Ok(updated);
        }

        /// <summary>
        /// Deletes an employee grade by its ID.
        /// </summary>
        /// <param name="id">The ID of the employee grade to delete.</param>
        /// <returns>No content if deletion is successful.</returns>
        /// <permission>Requires permission to manage employee grade masters.</permission>
        /// <response code="204">If employee grade was successfully deleted</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If employee grade with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageEmployeeGradeMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            var existing = await _employeeGradeService.GetEmployeeGradeAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Employee grade with ID {id} not found" });

            await _employeeGradeService.DeleteEmployeeGradeAsync(id, userId);

            return NoContent();
        }

        /// <summary>
        /// Retrieves all employee grades for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter employee grades.</param>
        /// <returns>A list of employee grades for the specified company.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of employee grades for the company</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("company/{companyId}")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeGradeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByCompanyId(Guid companyId)
        {
            var grades = await _employeeGradeService.GetByCompanyIdAsync(companyId);
            return Ok(grades);
        }
    }
}
