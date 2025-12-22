using HRMS_Application.Interfaces.QuarterMasterService;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.QuarterMasterController
{
    /// <summary>
    /// Controller for managing quarter master operations such as add, get, update, and delete.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class QuarterMasterController : ControllerBase
    {
        private readonly IQuarterMasterService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="QuarterMasterController"/> class.
        /// </summary>
        /// <param name="service">Quarter master service instance.</param>
        /// <param name="user">Current user accessor instance.</param>
        public QuarterMasterController(IQuarterMasterService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Adds a new quarter master record.
        /// </summary>
        /// <param name="dto">Quarter master data transfer object.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Action result indicating the outcome of the operation.</returns>
        [HttpPost]        
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] HRMS_Domain.Models.DTOs.QuarterMaster.QuarterMasterDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.FromMonth) || string.IsNullOrWhiteSpace(dto.EndMonth))
            {
                return BadRequest("Invalid quarter data.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }
            await _service.AddQuarter(dto, userId, companyId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Retrieves quarter master records.
        /// </summary>
        /// <param name="qId">Quarter ID to filter by (optional).</param>
        /// <param name="pageNo">Page number for pagination.</param>
        /// <param name="pageSize">Page size for pagination.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Action result containing the list of quarters.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? qId, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }
            var quarters = await _service.GetQuarters(companyId, qId, pageNo, pageSize, cancellationToken);
            if (quarters == null)
            {
                return NotFound("No quarter found.");
            }
            return Ok(quarters);
        }

        /// <summary>
        /// Updates an existing quarter master record.
        /// </summary>
        /// <param name="dto">Quarter master data transfer object.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Action result indicating the outcome of the operation.</returns>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] HRMS_Domain.Models.DTOs.QuarterMaster.QuarterMasterDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null || dto.Qid <= 0 || string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.FromMonth) || string.IsNullOrWhiteSpace(dto.EndMonth))
            {
                return BadRequest("Invalid quarter data.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }
            await _service.UpdateQuarter(dto, userId, companyId, cancellationToken);
            return NoContent();
        }

        /// <summary>
        /// Deletes a quarter master record by its ID.
        /// </summary>
        /// <param name="qId">Quarter ID to delete.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>Action result indicating the outcome of the operation.</returns>
        [HttpDelete("{qId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int qId, CancellationToken cancellationToken = default)
        {
            if (qId <= 0)
            {
                return BadRequest("Invalid quarter ID.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }
            await _service.DeleteQuarter(qId, userId, companyId, cancellationToken);
            return NoContent();
        }

        [HttpGet("goals")]
        public async Task<IActionResult> GetGoalsDropdown(
            [FromQuery] int? qId,
            CancellationToken ct)
        {
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company.");

            var result = await _service
                .GetGoalsDropdownAsync(companyId, qId, ct);

            return Ok(result);
        }
        
        [HttpGet("reviews")]
        public async Task<IActionResult> GetReviewsDropdown(
            [FromQuery] int? qId,
            CancellationToken ct)
        {
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company.");

            var result = await _service
                .GetReviewsDropdownAsync(companyId, qId, ct);

            return Ok(result);
        }

    }
}
