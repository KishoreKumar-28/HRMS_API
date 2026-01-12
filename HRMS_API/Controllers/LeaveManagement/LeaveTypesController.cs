using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.LeaveManagement
{
    /// <summary>
    /// API endpoints for managing leave types in the HR system.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 204 for no content, 400 for bad requests, 404 for not found, and 500 for internal errors.
    ///
    /// Requires permission(s):
    /// <list type="bullet">
    /// <item><description><c>GlobalMasters.ManageLeaveTypesMasters</c> (create/update/delete)</description></item>
    /// </list>
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class LeaveTypesController : ControllerBase
    {
        private readonly ILeaveTypeService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the LeaveTypesController class.
        /// </summary>
        /// <param name="service">Service for leave type business logic.</param>
        /// <param name="user">Current user accessor.</param>
        /// <param name="options">Permission settings.</param>
        public LeaveTypesController(ILeaveTypeService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Gets all leave types.
        /// </summary>
        /// <returns>HTTP 200 with collection of leave types.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of leave types</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<LeaveTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get()
        {
            var leaveTypes = await _service.GetAllLeaveTypesAsync();
            return Ok(leaveTypes);
        }

        /// <summary>
        /// Gets a specific leave type by ID.
        /// </summary>
        /// <param name="id">Leave type ID.</param>
        /// <returns>HTTP 200 with LeaveTypeDto if found, otherwise HTTP 404.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the leave type with the specified ID</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If leave type with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(LeaveTypeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            var leaveType = await _service.GetLeaveTypeAsync(id);
            if (leaveType == null)
                return NotFound(new { message = $"Leave type with ID {id} not found" });

            return Ok(leaveType);
        }

        /// <summary>
        /// Creates a new leave type.
        /// </summary>
        /// <param name="leaveTypeDto">Leave type data.</param>
        /// <returns>HTTP 201 with created LeaveTypeDto, or HTTP 400/500 on error.</returns>
        /// <permission>Requires SuperAdmin role.</permission>
        /// <response code="201">Returns the newly created leave type</response>
        /// <response code="400">If the leave type data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(LeaveTypeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] LeaveTypeDto leaveTypeDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageLeaveTypesMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (leaveTypeDto == null)
                return BadRequest(new { message = "Leave type data cannot be null" });

            leaveTypeDto.CreatedBy = _user.UserIdInt();

            var createdDto = await _service.CreateLeaveTypeAsync(leaveTypeDto);
            if (createdDto == null)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "A problem happened while handling your request." });

            return CreatedAtAction(nameof(GetById), new { id = createdDto.LeaveTypeId }, createdDto);
        }

        /// <summary>
        /// Updates an existing leave type.
        /// </summary>
        /// <param name="id">Leave type ID.</param>
        /// <param name="leaveTypeDto">Updated leave type data.</param>
        /// <returns>HTTP 200 on success, HTTP 400/404 on error.</returns>
        /// <permission>Requires SuperAdmin role.</permission>
        /// <response code="200">Returns the updated leave type</response>
        /// <response code="400">If the leave type data is null or invalid, or if IDs don't match</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If leave type with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(LeaveTypeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] LeaveTypeDto leaveTypeDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageLeaveTypesMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (leaveTypeDto == null)
                return BadRequest(new { message = "Leave type data cannot be null" });

            if (id != leaveTypeDto.LeaveTypeId)
                return BadRequest(new { message = "ID in route must match ID in request body" });

            var leaveType = await _service.GetLeaveTypeAsync(leaveTypeDto.LeaveTypeId);
            if (leaveType == null)
                return NotFound(new { message = $"Leave type with ID {id} not found" });

            leaveTypeDto.EditedBy = _user.UserIdInt();

            var result = await _service.UpdateLeaveTypeAsync(leaveTypeDto);

            return Ok(result);
        }

        /// <summary>
        /// Deletes a leave type by ID.
        /// </summary>
        /// <param name="id">Leave type ID.</param>
        /// <returns>HTTP 204 on success, HTTP 404 if not found.</returns>
        /// <permission>Requires SuperAdmin role.</permission>
        /// <response code="204">If leave type was successfully deleted</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If leave type with the specified ID is not found</response>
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
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageLeaveTypesMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            var leaveType = await _service.GetLeaveTypeAsync(id);
            if (leaveType == null)
                return NotFound(new { message = $"Leave type with ID {id} not found" });

            await _service.DeleteLeaveTypeAsync(id, userId);

            return NoContent();
        }

        /// <summary>
        /// Gets all leave types for a specific company.
        /// </summary>
        /// <param name="companyId">Company ID (Guid).</param>
        /// <returns>HTTP200 with collection of leave types for the company.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of leave types for the company</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("company/{companyId}")]
        [ProducesResponseType(typeof(IEnumerable<LeaveTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByCompanyId(Guid companyId)
        {
            var leaveTypes = await _service.GetByCompanyIdAsync(companyId);
            return Ok(leaveTypes);
        }
    }
}
