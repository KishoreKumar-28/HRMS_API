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
    /// API controller for managing offboard exit reason master data.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OffboardExitReasonController : ControllerBase
    {
        private readonly IOffboardExitReasonService _exitReasonService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="OffboardExitReasonController"/> class.
        /// </summary>
        /// <param name="exitReasonService">Service for exit reason operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings.</param>
        public OffboardExitReasonController(IOffboardExitReasonService exitReasonService, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _exitReasonService = exitReasonService ?? throw new ArgumentNullException(nameof(exitReasonService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = options?.Value ?? throw new ArgumentNullException(nameof(options));
        }

        /// <summary>
        /// Retrieves all offboard exit reasons.
        /// </summary>
        /// <returns>A list of offboard exit reasons.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of exit reasons</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<OffboardExitReasonDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var exitReasons = await _exitReasonService.GetAllOffboardExitReasonsAsync();
            return Ok(exitReasons);
        }

        /// <summary>
        /// Retrieves an offboard exit reason by its ID.
        /// </summary>
        /// <param name="id">The ID of the exit reason.</param>
        /// <returns>The exit reason if found; otherwise, 404.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the exit reason with the specified ID</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If exit reason with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OffboardExitReasonDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            var exitReason = await _exitReasonService.GetOffboardExitReasonAsync(id);
            if (exitReason == null)
                return NotFound(new { message = $"Exit reason with ID {id} not found" });
            return Ok(exitReason);
        }

        /// <summary>
        /// Creates a new offboard exit reason.
        /// </summary>
        /// <param name="exitReasonDto">The exit reason data to create.</param>
        /// <returns>The created exit reason.</returns>
        /// <permission>Requires permission to manage offboard exit reasons.</permission>
        /// <response code="201">Returns the newly created exit reason</response>
        /// <response code="400">If the exit reason data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(OffboardExitReasonDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] OffboardExitReasonDto exitReasonDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.Offboarding.ManageExitReason, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (exitReasonDto == null)
                return BadRequest(new { message = "Exit reason data cannot be null" });

            exitReasonDto.CreatedBy = _user.UserIdInt();

            var created = await _exitReasonService.CreateOffboardExitReasonAsync(exitReasonDto);
            if (created == null)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "A problem happened while handling your request." });

            return CreatedAtAction(nameof(GetById), new { id = created.ExitReasonId }, created);
        }

        /// <summary>
        /// Updates an existing offboard exit reason.
        /// </summary>
        /// <param name="id">The ID of the exit reason to update.</param>
        /// <param name="exitReasonDto">The updated exit reason data.</param>
        /// <returns>The updated exit reason if successful.</returns>
        /// <permission>Requires permission to manage offboard exit reasons.</permission>
        /// <response code="200">Returns the updated exit reason</response>
        /// <response code="400">If the exit reason data is null or invalid, or if IDs don't match</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If exit reason with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(OffboardExitReasonDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] OffboardExitReasonDto exitReasonDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.Offboarding.ManageExitReason, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (exitReasonDto == null)
                return BadRequest(new { message = "Exit reason data cannot be null" });

            if (id != exitReasonDto.ExitReasonId)
                return BadRequest(new { message = "ID in route must match ID in request body" });

            var existing = await _exitReasonService.GetOffboardExitReasonAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Exit reason with ID {id} not found" });

            exitReasonDto.EditedBy = _user.UserIdInt();

            var updated = await _exitReasonService.UpdateOffboardExitReasonAsync(exitReasonDto);

            return Ok(updated);
        }

        /// <summary>
        /// Deletes an offboard exit reason by its ID.
        /// </summary>
        /// <param name="id">The ID of the exit reason to delete.</param>
        /// <returns>No content if deletion is successful.</returns>
        /// <permission>Requires permission to manage offboard exit reasons.</permission>
        /// <response code="204">If exit reason was successfully deleted</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If exit reason with the specified ID is not found</response>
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
            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.Offboarding.ManageExitReason, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            var existing = await _exitReasonService.GetOffboardExitReasonAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Exit reason with ID {id} not found" });

            await _exitReasonService.DeleteOffboardExitReasonAsync(id, userId);

            return NoContent();
        }

        /// <summary>
        /// Retrieves all offboard exit reasons for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter exit reasons.</param>
        /// <returns>A list of exit reasons for the specified company.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of exit reasons for the company</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("company/{companyId}")]
        [ProducesResponseType(typeof(IEnumerable<OffboardExitReasonDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByCompanyId(Guid companyId)
        {
            var exitReasons = await _exitReasonService.GetByCompanyIdAsync(companyId);
            return Ok(exitReasons);
        }

        /// <summary>
        /// Retrieves all offboard exit reasons for a specific exit type.
        /// </summary>
        /// <param name="exitTypeId">The exit type ID to filter reasons.</param>
        /// <returns>A list of exit reasons for the specified exit type.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of exit reasons for the exit type</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("exittype/{exitTypeId}")]
        [ProducesResponseType(typeof(IEnumerable<OffboardExitReasonDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByExitTypeId(int exitTypeId)
        {
            var exitReasons = await _exitReasonService.GetByExitTypeIdAsync(exitTypeId);
            return Ok(exitReasons);
        }
    }
}
