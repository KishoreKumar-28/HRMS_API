using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Masters
{
    /// <summary>
    /// Controller for managing Marital Status master data.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class MaritalStatusMasterController : ControllerBase
    {
        private readonly IMaritalStatusMasterService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="MaritalStatusMasterController"/> class.
        /// </summary>
        /// <param name="service">The service for Marital Status operations.</param>
        /// <param name="user">The accessor for current user information.</param>
        public MaritalStatusMasterController(IMaritalStatusMasterService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Gets all active marital statuses.
        /// </summary>
        /// <returns>A list of active marital statuses.</returns>
        [HttpGet("all")]
        [ProducesResponseType(typeof(IEnumerable<MaritalStatusMasterDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var maritalStatuses = await _service.GetAllMaritalStatusesAsync();
            return Ok(maritalStatuses);
        }

        /// <summary>
        /// Gets a marital status by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the marital status.</param>
        /// <returns>The marital status if found; otherwise, NotFound.</returns>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(MaritalStatusMasterDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var maritalStatus = await _service.GetMaritalStatusByIdAsync(id);
            if (maritalStatus == null)
            {
                return NotFound();
            }
            return Ok(maritalStatus);
        }

        /// <summary>
        /// Creates a new marital status.
        /// </summary>
        /// <param name="dto">The marital status data to create.</param>
        /// <returns>The created marital status.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(MaritalStatusMasterDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] MaritalStatusMasterDto dto)
        {
            var canCreate = _user.Roles.Contains("Super Admin");

            if (!canCreate)

                return Forbid();
            if (dto == null)
                return BadRequest("Invalid marital status data.");
            dto.CreatedBy = _user.UserIdInt();
            var createdMaritalStatus = await _service.CreateMaritalStatusAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdMaritalStatus.MaritalStatusId }, createdMaritalStatus);
        }

        /// <summary>
        /// Updates an existing marital status.
        /// </summary>
        /// <param name="id">The unique identifier of the marital status.</param>
        /// <param name="dto">The updated marital status data.</param>
        /// <returns>The updated marital status if successful; otherwise, NotFound.</returns>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(MaritalStatusMasterDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] MaritalStatusMasterDto dto)
        {
            var canUpdate = _user.Roles.Contains("Super Admin");

            if (!canUpdate)
                return Forbid();

            if (dto == null)
                return BadRequest("Invalid marital status data.");
            dto.MaritalStatusId = id;
            dto.EditedBy = _user.UserIdInt();
            var updatedMaritalStatus = await _service.UpdateMaritalStatusAsync(dto);
            if (updatedMaritalStatus == null)
                return NotFound();
            return Ok(updatedMaritalStatus);
        }

        /// <summary>
        /// Deletes a marital status by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the marital status to delete.</param>
        /// <returns>NoContent if deleted; otherwise, NotFound.</returns>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var canDelete = _user.Roles.Contains("Super Admin");
            if (!canDelete)
                return Forbid();

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            var result = await _service.DeleteMaritalStatusAsync(id, userId);
            if (!result)
                return NotFound();
            return NoContent();
        }
    }
}
