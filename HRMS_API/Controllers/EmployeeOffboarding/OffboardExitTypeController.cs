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
    /// API controller for managing offboard exit type master data.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class OffboardExitTypeController : ControllerBase
    {
        private readonly IOffboardExitTypeService _exitTypeService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="OffboardExitTypeController"/> class.
        /// </summary>
        /// <param name="exitTypeService">Service for exit type operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings.</param>
        public OffboardExitTypeController(IOffboardExitTypeService exitTypeService, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _exitTypeService = exitTypeService ?? throw new ArgumentNullException(nameof(exitTypeService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
            _permissions = options?.Value ?? throw new ArgumentNullException(nameof(options));
        }

        /// <summary>
        /// Retrieves all offboard exit types.
        /// </summary>
        /// <returns>A list of offboard exit types.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of exit types</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<OffboardExitTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            var exitTypes = await _exitTypeService.GetAllOffboardExitTypesAsync();
            return Ok(exitTypes);
        }

        /// <summary>
        /// Retrieves an offboard exit type by its ID.
        /// </summary>
        /// <param name="id">The ID of the exit type.</param>
        /// <returns>The exit type if found; otherwise, 404.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the exit type with the specified ID</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="404">If exit type with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OffboardExitTypeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            var exitType = await _exitTypeService.GetOffboardExitTypeAsync(id);
            if (exitType == null)
                return NotFound(new { message = $"Exit type with ID {id} not found" });
            return Ok(exitType);
        }

        /// <summary>
        /// Creates a new offboard exit type.
        /// </summary>
        /// <param name="exitTypeDto">The exit type data to create.</param>
        /// <returns>The created exit type.</returns>
        /// <permission>Requires permission to manage offboard exit types.</permission>
        /// <response code="201">Returns the newly created exit type</response>
        /// <response code="400">If the exit type data is null or invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost]
        [ProducesResponseType(typeof(OffboardExitTypeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] OffboardExitTypeDto exitTypeDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.Offboarding.ManageExitType, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (exitTypeDto == null)
                return BadRequest(new { message = "Exit type data cannot be null" });

            exitTypeDto.CreatedBy = _user.UserIdInt();

            var created = await _exitTypeService.CreateOffboardExitTypeAsync(exitTypeDto);
            if (created == null)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "A problem happened while handling your request." });

            return CreatedAtAction(nameof(GetById), new { id = created.ExitTypeId }, created);
        }

        /// <summary>
        /// Updates an existing offboard exit type.
        /// </summary>
        /// <param name="id">The ID of the exit type to update.</param>
        /// <param name="exitTypeDto">The updated exit type data.</param>
        /// <returns>The updated exit type if successful.</returns>
        /// <permission>Requires permission to manage offboard exit types.</permission>
        /// <response code="200">Returns the updated exit type</response>
        /// <response code="400">If the exit type data is null or invalid, or if IDs don't match</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If exit type with the specified ID is not found</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(OffboardExitTypeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] OffboardExitTypeDto exitTypeDto)
        {
            int userId = _user.UserIdInt();
            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.Offboarding.ManageExitType, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            if (exitTypeDto == null)
                return BadRequest(new { message = "Exit type data cannot be null" });

            if (id != exitTypeDto.ExitTypeId)
                return BadRequest(new { message = "ID in route must match ID in request body" });

            var existing = await _exitTypeService.GetOffboardExitTypeAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Exit type with ID {id} not found" });

            exitTypeDto.EditedBy = _user.UserIdInt();

            var updated = await _exitTypeService.UpdateOffboardExitTypeAsync(exitTypeDto);

            return Ok(updated);
        }

        /// <summary>
        /// Deletes an offboard exit type by its ID.
        /// </summary>
        /// <param name="id">The ID of the exit type to delete.</param>
        /// <returns>No content if deletion is successful.</returns>
        /// <permission>Requires permission to manage offboard exit types.</permission>
        /// <response code="204">If exit type was successfully deleted</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have permission</response>
        /// <response code="404">If exit type with the specified ID is not found</response>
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
            var canPerformAction = await _user.HasPermissionAsync(userId, _permissions.Offboarding.ManageExitType, default);

            if (!canPerformAction)
            {
                return Forbid();
            }

            var existing = await _exitTypeService.GetOffboardExitTypeAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Exit type with ID {id} not found" });

            await _exitTypeService.DeleteOffboardExitTypeAsync(id, userId);

            return NoContent();
        }

        /// <summary>
        /// Retrieves all offboard exit types for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter exit types.</param>
        /// <returns>A list of exit types for the specified company.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of exit types for the company</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("company/{companyId}")]
        [ProducesResponseType(typeof(IEnumerable<OffboardExitTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByCompanyId(Guid companyId)
        {
            var exitTypes = await _exitTypeService.GetByCompanyIdAsync(companyId);
            return Ok(exitTypes);
        }

        /// <summary>
        /// Retrieves all offboard exit types with their associated reasons.
        /// </summary>
        /// <param name="companyId">Optional company ID to filter exit types. If not provided, returns all exit types.</param>
        /// <returns>A list of exit types with their associated reasons.</returns>
        /// <permission>Requires any authenticated user.</permission>
        /// <response code="200">Returns the collection of exit types with their reasons</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="500">If there was an internal server error</response>
        /// <remarks>
        /// Sample response:
        /// 
        ///     GET /api/OffboardExitType/with-reasons
        ///     [
        ///       {
        ///         "exitTypeId": 1,
        ///         "exitTypeName": "Resignation",
        ///         "shortCode": "RES",
        ///         "reasons": [
        ///           {
        ///             "exitReasonId": 10,
        ///             "exitReasonName": "Better Opportunity"
        ///           },
        ///           {
        ///             "exitReasonId": 11,
        ///             "exitReasonName": "Higher Studies"
        ///           }
        ///         ]
        ///       }
        ///     ]
        /// 
        /// </remarks>
        [HttpGet("with-reasons")]
        [ProducesResponseType(typeof(IEnumerable<OffboardExitTypeWithReasonsDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetExitTypesWithReasons([FromQuery] Guid? companyId = null)
        {
            var exitTypesWithReasons = await _exitTypeService.GetExitTypesWithReasonsAsync(companyId);
            return Ok(exitTypesWithReasons);
        }
    }
}
