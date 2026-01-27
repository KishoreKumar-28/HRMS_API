using HRMS_Application.Interfaces.AnnualReview.Masters;
using HRMS_Domain.Models.DTOs.AnnualReview.Masters;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers.AnnualReview
{
    /// <summary>
    /// Controller for managing global annual master tabs.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GlobalAnnualMasterController : ControllerBase
    {
        private readonly IGlobalAnnualMasterService _service;
        private readonly CurrentUserAccessor _userAccessor;

        public GlobalAnnualMasterController(IGlobalAnnualMasterService service, CurrentUserAccessor userAccessor)
        {
            _service = service;
            _userAccessor = userAccessor;
        }

        /// <summary>
        /// Retrieves the annual review tabs for a specific company or as a flat list.
        /// </summary>
        /// <param name="companyId">Optional. The company ID. If not provided, it is retrieved from the user token.</param>
        /// <param name="id">Optional. The specific tab ID to retrieve.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A list of tabs or a single tab if ID is provided.</returns>
        [HttpGet("tabs")]
        [ProducesResponseType(typeof(List<GlobalAnnualMasterDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetTabs([FromQuery] Guid? companyId, [FromQuery] int? id, CancellationToken ct)
        {
            var targetCompanyId = companyId ?? _userAccessor.CompanyId();
            if (targetCompanyId == Guid.Empty) return BadRequest("Invalid CompanyId");

            var result = await _service.GetTabsAsync(targetCompanyId, id, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new tab configuration for the current company.
        /// </summary>
        /// <param name="dto">The tab creation details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The ID of the created tab.</returns>
        [HttpPost("tabs")]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateTab([FromBody] GlobalAnnualMasterCreateDto dto, CancellationToken ct)
        {
            int userId = _userAccessor.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            var id = await _service.CreateTabAsync(dto, userId, ct);
            return CreatedAtAction(nameof(GetTabs), new { id }, id);
        }

        /// <summary>
        /// Updates an existing tab configuration.
        /// </summary>
        /// <param name="dto">The update details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message.</returns>
        [HttpPut("tabs")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateTab([FromBody] GlobalAnnualMasterUpdateDto dto, CancellationToken ct)
        {
            try
            {
                int userId = _userAccessor.UserIdInt();
                if (userId <= 0)
                    return Unauthorized("Invalid user information in token.");

                if (dto.CompanyId == Guid.Empty)
                    dto.CompanyId = _userAccessor.CompanyId();

                await _service.UpdateTabAsync(dto, userId, ct);
                return Ok(new { message = "Tab updated successfully" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Deletes (soft-deactivates) a tab configuration.
        /// </summary>
        /// <param name="id">The ID of the tab to delete.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message.</returns>
        [HttpDelete("tabs/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteTab(int id, CancellationToken ct)
        {
            int userId = _userAccessor.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            var companyId = _userAccessor.CompanyId();
            await _service.DeleteTabAsync(id, companyId, userId, ct);
            return Ok(new { message = "Tab deleted successfully" });
        }
    }
}
