using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Talent_Acquistion
{
    /// <summary>
    /// Manages CRUD operations for Preoffer Templates including creation, update,
    /// retrieval, and deletion within a company context.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PreofferTemplatesController : ControllerBase
    {
        private readonly IPreOfferMasterService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="PreofferTemplatesController"/>.
        /// </summary>
        /// <param name="service">The service handling Preoffer Template operations.</param>
        /// <param name="user">Provides access to the current authenticated user.</param>
        /// <param name="options">Configuration settings for permissions.</param>
        public PreofferTemplatesController(
            IPreOfferMasterService service,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        /// <summary>
        /// Retrieves a paginated list of Preoffer Templates filtered by optional parameters.
        /// </summary>
        /// <param name="id">Optional template ID filter.</param>
        /// <param name="branchId">Optional branch ID filter.</param>
        /// <param name="pageNo">Page number for pagination.</param>
        /// <param name="pageSize">Page size for pagination.</param>
        /// <param name="companyId">Company ID to fetch templates for.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A paginated list of Preoffer Templates.</returns>
        /// <response code="200">Returns a paginated result, even if empty.</response>
        /// <response code="400">If companyId is missing or invalid.</response>
        [HttpGet("PreofferTemplates")]
        public async Task<ActionResult<PagedResult<PreofferTemplateDto>>> GetPreofferTemplates(
            [FromQuery] short? id,
            [FromQuery] short? branchId,
            [FromQuery] int? pageNo,
            [FromQuery] int? pageSize,
            [FromQuery] Guid? companyId,
            CancellationToken ct)
        {
            if (!companyId.HasValue || companyId.Value == Guid.Empty)
                return BadRequest("companyId is required.");

            var result = await _service.GetPreofferTemplatesAsync(
                id,
                branchId,
                companyId.Value,
                pageNo,
                pageSize,
                ct);

            if (result == null || !result.Items.Any())
            {
                return Ok(new PagedResult<PreofferTemplateDto>
                {
                    Items = new List<PreofferTemplateDto>(),
                    TotalCount = 0,
                    PageNo = pageNo ?? 0,
                    PageSize = pageSize ?? 0
                });
            }

            return Ok(result);
        }

        /// <summary>
        /// Creates a new Preoffer Template.
        /// </summary>
        /// <param name="request">Template creation data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The created template with a location header.</returns>
        /// <response code="201">If the template is created successfully.</response>
        /// <response code="400">If the request body is invalid.</response>
        /// <response code="401">If the user is unauthorized.</response>
        /// <response code="403">If the user lacks required permissions.</response>
        [Authorize]
        [HttpPost("PreofferTemplates")]
        public async Task<IActionResult> AddPreofferTemplate(
            [FromBody] PreofferTemplateRequest request,
            CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (request == null)
                return BadRequest("Request body is required.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var created = await _service.AddPreofferTemplateAsync(request, userId, ct);

            return CreatedAtAction(
                nameof(GetPreofferTemplates),
                new { preofferId = created.PreofferId },
                created
            );
        }

        /// <summary>
        /// Updates an existing Preoffer Template.
        /// </summary>
        /// <param name="id">ID of the template to update.</param>
        /// <param name="request">Updated template data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A success message or an error.</returns>
        /// <response code="200">If update is successful.</response>
        /// <response code="400">If input parameters are invalid.</response>
        /// <response code="401">If user is unauthorized.</response>
        /// <response code="403">If user lacks permissions.</response>
        /// <response code="404">If template is not found.</response>
        [Authorize]
        [HttpPut("PreofferTemplates")]
        public async Task<IActionResult> UpdatePreofferTemplate(
            [FromQuery] short id,
            [FromBody] PreofferTemplateRequest request,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Invalid PreofferId.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (request == null)
                return BadRequest("Request body is required.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.UpdatePreofferTemplateAsync(id, request, userId, ct);

            if (!result)
                return NotFound($"PreofferTemplate with Id={id} not found.");

            return Ok("Preoffer template updated successfully.");
        }

        /// <summary>
        /// Deletes a Preoffer Template (soft delete).
        /// </summary>
        /// <param name="id">Template ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">If delete succeeds.</response>
        /// <response code="400">If template ID is invalid.</response>
        /// <response code="401">If user is unauthorized.</response>
        /// <response code="403">If user lacks permission.</response>
        /// <response code="404">If template is not found.</response>
        [Authorize]
        [HttpDelete("PreofferTemplates")]
        public async Task<IActionResult> DeletePreofferTemplate([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Invalid PreofferId.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var deleted = await _service.DeletePreofferTemplateAsync(id, userId, ct);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
