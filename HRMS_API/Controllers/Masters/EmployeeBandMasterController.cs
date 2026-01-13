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
    /// API controller for managing employee band master data.
    /// </summary>
    /// <remarks>
    /// Requires permission(s):
    /// <list type="bullet">
    /// <item><description><c>GlobalMasters.ManageEmployeeBandMasters</c> (create/update/delete)</description></item>
    /// </list>
    /// </remarks>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EmployeeBandMasterController : ControllerBase
    {
        private readonly IEmployeeBandService _employeeBandService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeBandMasterController"/> class.
        /// </summary>
        /// <param name="employeeBandService">Service for employee band operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings.</param>
        public EmployeeBandMasterController(IEmployeeBandService employeeBandService, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _employeeBandService = employeeBandService ?? throw new ArgumentNullException(nameof(employeeBandService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Retrieves all employee bands.
        /// </summary>
        /// <returns>A list of employee bands.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of employee bands</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EmployeeBandDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var bands = await _employeeBandService.GetAllEmployeeBandsAsync();
            return Ok(bands);
        }

        /// <summary>
        /// Retrieves an employee band by its ID.
        /// </summary>
        /// <param name="id">The ID of the employee band.</param>
        /// <returns>The employee band if found; otherwise, 404.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the employee band with the specified ID</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If employee band with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(EmployeeBandDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            var band = await _employeeBandService.GetEmployeeBandAsync(id);
            if (band == null)
                return NotFound(new { message = $"Employee band with ID {id} not found" });
            return Ok(band);
        }

        /// <summary>
        /// Creates a new employee band.
        /// </summary>
        /// <param name="bandDto">The employee band data to create.</param>
        /// <returns>The created employee band.</returns>
        /// <permission>Requires permission to manage employee band masters.</permission>
        /// <response code="201">Returns the newly created employee band</response>
        /// <response code="400">If the employee band data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(EmployeeBandDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] EmployeeBandDto bandDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageEmployeeBandMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (bandDto == null)
                return BadRequest(new { message = "Employee band data cannot be null" });

            bandDto.CreatedBy = _user.UserIdInt();

            var created = await _employeeBandService.CreateEmployeeBandAsync(bandDto);
            if (created == null)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "A problem happened while handling your request." });

            return CreatedAtAction(nameof(GetById), new { id = created.BandId }, created);
        }

        /// <summary>
        /// Updates an existing employee band.
        /// </summary>
        /// <param name="id">The ID of the employee band to update.</param>
        /// <param name="bandDto">The updated employee band data.</param>
        /// <returns>The updated employee band if successful.</returns>
        /// <permission>Requires permission to manage employee band masters.</permission>
        /// <response code="200">Returns the updated employee band</response>
        /// <response code="400">If the employee band data is null or invalid, or if IDs don't match</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If employee band with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(EmployeeBandDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeBandDto bandDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageEmployeeBandMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (bandDto == null)
                return BadRequest(new { message = "Employee band data cannot be null" });

            if (id != bandDto.BandId)
                return BadRequest(new { message = "ID in route must match ID in request body" });

            var existing = await _employeeBandService.GetEmployeeBandAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Employee band with ID {id} not found" });

            bandDto.EditedBy = _user.UserIdInt();

            var updated = await _employeeBandService.UpdateEmployeeBandAsync(bandDto);

            return Ok(updated);
        }

        /// <summary>
        /// Deletes an employee band by its ID.
        /// </summary>
        /// <param name="id">The ID of the employee band to delete.</param>
        /// <returns>No content if deletion is successful.</returns>
        /// <permission>Requires permission to manage employee band masters.</permission>
        /// <response code="204">If employee band was successfully deleted</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If employee band with the specified ID is not found</response>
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
            var canPerformAction = await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.ManageEmployeeBandMasters, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            var existing = await _employeeBandService.GetEmployeeBandAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Employee band with ID {id} not found" });

            await _employeeBandService.DeleteEmployeeBandAsync(id, userId);

            return NoContent();
        }

        /// <summary>
        /// Retrieves all employee bands for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter employee bands.</param>
        /// <returns>A list of employee bands for the specified company.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of employee bands for the company</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("company/{companyId}")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeBandDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByCompanyId(Guid companyId)
        {
            var bands = await _employeeBandService.GetByCompanyIdAsync(companyId);
            return Ok(bands);
        }
    }
}
