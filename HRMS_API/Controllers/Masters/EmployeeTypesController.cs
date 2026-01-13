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
    /// Controller for managing Employee Types.
    /// Provides endpoints to create, read, update, and delete employee types.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 201 for creation, 204 for no content, 400 for bad requests, 404 for not found, and 500 for internal errors.
    ///
    /// Requires permission(s):
    /// <list type="bullet">
    /// <item><description><c>GlobalMasters.ManageEmployeeTypesMasters</c> (create/update/delete)</description></item>
    /// </list>
    /// </remarks>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class EmployeeTypesController : ControllerBase
    {
        private readonly IEmployeeTypeService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the EmployeeTypesController class.
        /// </summary>
        /// <param name="service">Service for employee type business logic.</param>
        /// <param name="user">Current user accessor for user information.</param>
        /// <param name="options">Permission settings.</param>
        public EmployeeTypesController(IEmployeeTypeService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Gets all employee types.
        /// </summary>
        /// <returns>HTTP 200 with collection of employee types.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of employee types</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EmployeeTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var empTypes = await _service.GetAllEmployeeTypesAsync();
            return Ok(empTypes);
        }

        /// <summary>
        /// Gets a specific employee type by ID.
        /// </summary>
        /// <param name="id">Employee type ID.</param>
        /// <returns>HTTP 200 with EmployeeTypeDto if found, otherwise HTTP 404.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the employee type with the specified ID</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If employee type with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(EmployeeTypeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            var empType = await _service.GetEmployeeTypeAsync(id);
            if (empType == null)
                return NotFound(new { message = $"Employee type with ID {id} not found" });
                
            return Ok(empType);
        }

        /// <summary>
        /// Creates a new employee type.
        /// </summary>
        /// <param name="empTypeDto">Employee type data.</param>
        /// <returns>HTTP 201 with created EmployeeTypeDto, or HTTP 400/403/500 on error.</returns>
        /// <permission>Requires permission to manage employee type masters.</permission>
        /// <response code="201">Returns the newly created employee type</response>
        /// <response code="400">If the employee type data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(EmployeeTypeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] EmployeeTypeDto empTypeDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageEmployeeTypesMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (empTypeDto == null)
                return BadRequest(new { message = "Employee type data cannot be null" });

            empTypeDto.CreatedBy = _user.UserIdInt();

            var createdDto = await _service.CreateEmployeeTypeAsync(empTypeDto);
            if (createdDto == null)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "A problem happened while handling your request." });

            return CreatedAtAction(nameof(GetById), new { id = createdDto.EmpTypeId }, createdDto);
        }

        /// <summary>
        /// Updates an existing employee type.
        /// </summary>
        /// <param name="id">The employee type ID.</param>
        /// <param name="empTypeDto">Updated employee type data.</param>
        /// <returns>HTTP 200 on success with updated entity, HTTP 400/403/404/500 on error.</returns>
        /// <permission>Requires permission to manage employee type masters.</permission>
        /// <response code="200">Returns the updated employee type</response>
        /// <response code="400">If the employee type data is null or invalid, or if IDs don't match</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If employee type with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(EmployeeTypeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeTypeDto empTypeDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageEmployeeTypesMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (empTypeDto == null)
                return BadRequest(new { message = "Employee type data cannot be null" });

            if (id != empTypeDto.EmpTypeId)
                return BadRequest(new { message = "ID in route must match ID in request body" });

            var empType = await _service.GetEmployeeTypeAsync(empTypeDto.EmpTypeId);
            if (empType == null)
                return NotFound(new { message = $"Employee type with ID {id} not found" });

            empTypeDto.EditedBy = _user.UserIdInt();

            var result = await _service.UpdateEmployeeTypeAsync(empTypeDto);

            return Ok(result);
        }

        /// <summary>
        /// Deletes an employee type by ID.
        /// </summary>
        /// <param name="id">Employee type ID.</param>
        /// <returns>HTTP 204 on success, HTTP 403/404/500 on error.</returns>
        /// <permission>Requires permission to manage employee type masters.</permission>
        /// <response code="204">If employee type was successfully deleted</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If employee type with the specified ID is not found</response>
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
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageEmployeeTypesMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            var empType = await _service.GetEmployeeTypeAsync(id);
            if (empType == null)
                return NotFound(new { message = $"Employee type with ID {id} not found" });

            await _service.DeleteEmployeeTypeAsync(id, userId);

            return NoContent();
        }

        /// <summary>
        /// Gets all employee types for a specific company.
        /// </summary>
        /// <param name="companyId">Company ID (Guid).</param>
        /// <returns>HTTP200 with collection of employee types for the company.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of employee types for the company</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("company/{companyId}")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByCompanyId(Guid companyId)
        {
            var empTypes = await _service.GetByCompanyIdAsync(companyId);
            return Ok(empTypes);
        }
    }
}
