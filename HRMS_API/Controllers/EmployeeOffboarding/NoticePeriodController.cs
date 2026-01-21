using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// Controller for managing Employee Notice Period.
    /// Provides endpoints to manage notice period for employees.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 204 for no content, 400 for bad requests, 
    /// 403 for forbidden, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public sealed class NoticePeriodController : ControllerBase
    {
        private readonly INoticePeriodService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the NoticePeriodController class.
        /// </summary>
        /// <param name="service">Service for employee notice period business logic.</param>
        /// <param name="user">Current user accessor.</param>
        /// <param name="options">Permission settings.</param>
        public NoticePeriodController(INoticePeriodService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = options?.Value ?? throw new ArgumentNullException(nameof(options));
        }

        /// <summary>
        /// Gets all employee notice periods.
        /// </summary>
        /// <returns>HTTP 200 with collection of EmployeeNoticePeriodDto</returns>
        /// <permission>Requires permission to view notice period configurations.</permission>
        /// <response code="200">Returns the collection of notice periods</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("all")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeNoticePeriodDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var noticePeriods = await _service.GetAllEmployeeNoticePeriodsAsync();
            return Ok(noticePeriods);
        }

        /// <summary>
        /// Gets a specific notice period by employee type ID or notice ID.
        /// </summary>
        /// <param name="empTypeId">Employee Type ID.</param>
        /// <param name="id">Notice period ID (optional).</param>
        /// <returns>HTTP 200 with NoticePeriodDto if found, otherwise HTTP 404.</returns>
        /// <permission>Requires permission to view notice period configurations.</permission>
        /// <response code="200">Returns the notice period with the specified criteria</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If notice period is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(EmployeeNoticePeriodDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById([FromQuery] int empTypeId, [FromQuery] int? id)
        {
            var noticePeriod = await _service.GetEmployeeNoticePeriodAsync(empTypeId, id);
            if (noticePeriod == null)
                return NotFound(new { message = $"Notice period not found for employee type ID {empTypeId}" });

            return Ok(noticePeriod);
        }

        /// <summary>
        /// Creates a new notice period configuration.
        /// </summary>
        /// <param name="noticePeriodDto">Notice period data.</param>
        /// <returns>HTTP 201 with created NoticePeriodDto, or HTTP 400/403/500 on error.</returns>
        /// <permission>Requires permission to manage notice period configurations.</permission>
        /// <response code="201">Returns the newly created notice period</response>
        /// <response code="400">If the notice period data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(EmployeeNoticePeriodDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] EmployeeNoticePeriodDto noticePeriodDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.Offboarding.ManageNoticePeriod, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (noticePeriodDto == null)
                return BadRequest(new { message = "Notice period data cannot be null" });

            noticePeriodDto.CreatedBy = _user.UserIdInt();

            var createdDto = await _service.CreateEmployeeNoticePeriodAsync(noticePeriodDto);
            if (createdDto == null)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "A problem happened while handling your request." });

            return CreatedAtAction(nameof(GetById), new { empTypeId = createdDto.EmpTypeId, id = createdDto.EmpNoticeId }, createdDto);
        }

        /// <summary>
        /// Updates an existing notice period configuration.
        /// </summary>
        /// <param name="noticePeriodDto">Updated notice period data.</param>
        /// <returns>HTTP 200 on success with updated entity, HTTP 400/403/404/500 on error.</returns>
        /// <permission>Requires permission to manage notice period configurations.</permission>
        /// <response code="200">Returns the updated notice period</response>
        /// <response code="400">If the notice period data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If notice period is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPut]
        [ProducesResponseType(typeof(EmployeeNoticePeriodDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] EmployeeNoticePeriodDto noticePeriodDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.Offboarding.ManageNoticePeriod, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (noticePeriodDto == null)
                return BadRequest(new { message = "Notice period data cannot be null" });

            var noticePeriod = await _service.GetEmployeeNoticePeriodAsync(noticePeriodDto.EmpTypeId, noticePeriodDto.EmpNoticeId);
            if (noticePeriod == null)
                return NotFound(new { message = $"Notice period with ID {noticePeriodDto.EmpNoticeId} not found" });

            noticePeriodDto.EditedBy = _user.UserIdInt();

            var result = await _service.UpdateEmployeeNoticePeriodAsync(noticePeriodDto);

            return Ok(result);
        }

        /// <summary>
        /// Deletes a notice period configuration by ID.
        /// </summary>
        /// <param name="id">Notice period ID.</param>
        /// <returns>HTTP 204 on success, HTTP 403/404/500 on error.</returns>
        /// <permission>Requires permission to manage notice period configurations.</permission>
        /// <response code="204">If notice period was successfully deleted</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If notice period is not found</response>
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
            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.Offboarding.ManageNoticePeriod, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            var noticePeriod = await _service.GetEmployeeNoticePeriodAsync(id);
            if (noticePeriod == null)
                return NotFound(new { message = $"Notice period with ID {id} not found" });

            await _service.DeleteEmployeeNoticePeriodAsync(id, userId);

            return NoContent();
        }
    }
}
