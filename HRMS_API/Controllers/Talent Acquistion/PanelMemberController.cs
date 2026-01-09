using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;
using static HRMS_Domain.Constants.PermissionConstants;

namespace HRMS_API.Controllers.Talent_Acquistion
{
    /// <summary>
    /// Controller responsible for managing panel member configurations, including
    /// creation, updating, deletion, and retrieving panel users according to assigned roles.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PanelMemberController : ControllerBase
    {
        private readonly IPanelMembersService _panelService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        /// <summary>
        /// Initializes the <see cref="PanelMemberController"/>.
        /// </summary>
        /// <param name="panelService">Service handling panel member operations.</param>
        /// <param name="user">Provides access to authenticated user information.</param>
        /// <param name="options">Application permission settings.</param>
        public PanelMemberController(
            IPanelMembersService panelService,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options)
        {
            _panelService = panelService;
            _user = user;
            _options = options.Value;
        }

        // --------------------------------------------------------------------
        // GET PANEL MEMBERS
        // --------------------------------------------------------------------

        /// <summary>
        /// Retrieves a list of panel member configurations filtered by optional parameters.
        /// </summary>
        /// <param name="includeInactive">If true, includes inactive panel member records.</param>
        /// <param name="isPrimary">If true, returns only primary panel member roles.</param>
        /// <param name="isSecondary">If true, returns only secondary panel member roles.</param>
        /// <param name="companyId"></param>
        /// <param name="ct">Cancellation token to cancel request.</param>
        /// <returns>A list of panel member records.</returns>
        /// <response code="200">Returns list of panel members.</response>
        /// <response code="404">No records found.</response>
        /// <response code="401">User is unauthorized.</response>
        [Authorize]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetPanelMembers(
            [FromQuery] bool includeInactive = false,
            [FromQuery] bool isPrimary = false,
            [FromQuery] bool isSecondary = false,
            [FromQuery] Guid? companyId = null,
            CancellationToken ct = default)
        {
            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            // Permission check
            if (!await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.PanelMasterManage, ct))
                throw new SecurityException("You do not have permission.");

            var isSuperAdmin = _user.IsSuperAdmin();

            Guid resolvedCompanyId = Guid.Empty;

            if (isSuperAdmin)
            {
                if (!companyId.HasValue || companyId.Value == Guid.Empty)
                    return BadRequest("SuperAdmin must specify a valid companyId.");

                resolvedCompanyId = companyId.Value;
            }
            else
            {
                var companyIdClaim = _user.CompanyId();
            }

            var result = await _panelService.GetPanelMembersAsync(
                includeInactive,
                isPrimary,
                isSecondary,
                resolvedCompanyId,
                ct);

            if (result == null || !result.Any())
                return Ok(Array.Empty<object>());

            return Ok(result);
        }


        /// <summary>
        /// Creates a new panel member configuration. If an active panel exists,
        /// it will be deactivated before inserting the new configuration.
        /// </summary>
        /// <param name="dto">Primary and secondary role assignments for the panel.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Status of creation.</returns>
        /// <response code="201">Panel member created successfully.</response>
        /// <response code="400">Invalid input data.</response>
        /// <response code="401">User is unauthorized.</response>
        /// <response code="403">User does not have permission.</response>
        [Authorize]
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddPanelMember([FromBody] PanelMemberDto dto, CancellationToken ct)
        {
            if (dto == null || (dto.PrimaryMembers == null && dto.SecondaryMembers == null))
                return BadRequest("Invalid panel member data.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.PanelMasterManage, ct))
                throw new SecurityException("You do not have permission.");

            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;

            if (isSuperAdmin)
            {
                if (dto.CompanyId == null || dto.CompanyId == Guid.Empty)
                    return BadRequest("SuperAdmin must specify a valid companyId.");

                resolvedCompanyId = dto.CompanyId.Value;
            }
            else
            {
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) ||
                    !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");

                if (dto.CompanyId != null && dto.CompanyId != Guid.Empty && dto.CompanyId != resolvedCompanyId)
                    return Forbid("You are not allowed to specify a different companyId.");

                dto.CompanyId = resolvedCompanyId;
            }

            await _panelService.AddPanelMemberAsync(
                dto.PrimaryMembers,
                dto.SecondaryMembers,
                userId,
                dto.CompanyId.Value,
                ct
            );

            AppLogger.Info($"Panel member added successfully by UserId={userId} for CompanyId={dto.CompanyId}.");

            return Ok( new { message = "Panel member Added successfully." });
        }

        // --------------------------------------------------------------------
        // UPDATE PANEL MEMBER
        // --------------------------------------------------------------------

        /// <summary>
        /// Updates an existing panel member configuration.
        /// Deactivates the old record and creates a new configuration.
        /// </summary>
        /// <param name="id">The ID of the panel member record to update.</param>
        /// <param name="dto">Updated primary/secondary member role assignments.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Status of update.</returns>
        /// <response code="200">Update successful.</response>
        /// <response code="400">Invalid input.</response>
        /// <response code="401">User unauthorized.</response>
        /// <response code="403">User lacks required permissions.</response>
        /// <response code="404">Record not found.</response>
        [Authorize]
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdatePanelMember(int id, [FromBody] PanelMemberDto dto, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Invalid Panel Member Id.");

            if (dto == null || (dto.PrimaryMembers == null && dto.SecondaryMembers == null))
                return BadRequest("Invalid panel member data.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.PanelMasterManage, ct))
                throw new SecurityException("You do not have permission.");

            var updated = await _panelService.UpdatePanelMemberAsync(
                id,
                dto.PrimaryMembers,
                dto.SecondaryMembers,
                userId,
                ct);

            if (!updated)
                return NotFound($"Panel member with Id={id} not found.");

            return Ok(new { message = "Panel member updated successfully." });
        }

       

        /// <summary>
        /// Deletes (soft deletes) a panel member by Id by marking the record as inactive.
        /// </summary>
        /// <param name="id">Panel member Id to delete.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>No content on success.</returns>
        /// <response code="204">Panel member deleted successfully.</response>
        /// <response code="400">Invalid panel member Id.</response>
        /// <response code="401">User unauthorized.</response>
        /// <response code="403">User lacks permission.</response>
        /// <response code="404">Panel member not found.</response>
        [Authorize]
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeletePanelMember(int id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Panel Member Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.PanelMasterManage, ct))
                throw new SecurityException("You do not have permission.");

            var deleted = await _panelService.DeletePanelMemberAsync(id, userId, ct);

            if (!deleted)
                return NotFound($"Panel member with Id={id} not found.");

            return NoContent();
        }

        /// <summary>
        /// Retrieves users who belong to a panel's primary or secondary roles.
        /// Supports filtering, searching, and pagination.
        /// </summary>
        /// <param name="isPrimary">Filters users assigned to primary roles.</param>
        /// <param name="isSecondary">Filters users assigned to secondary roles.</param>
        /// <param name="searchText">Name-based search text.</param>
        /// <param name="pageNo">Page number.</param>
        /// <param name="pageSize">Number of records per page.</param>
        /// <param name="companyId">Company Id (SuperAdmin only).</param>
        /// <param name="userId">Optional specific userId filter.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A paginated list of users in specified panel roles.</returns>
        /// <response code="200">Returns paginated user list.</response>
        /// <response code="400">Bad request when companyId is missing for SuperAdmin.</response>
        /// <response code="401">Unauthorized user.</response>
        /// <response code="403">Forbidden for invalid companyId override.</response>
        /// <response code="404">No matching users found.</response>
        [Authorize]
        [HttpGet("users-by-role")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetPanelUsersByRole(
            [FromQuery] bool isPrimary = false,
            [FromQuery] bool isSecondary = false,
            [FromQuery] string? searchText = null,
            [FromQuery] int? pageNo = null,
            [FromQuery] int? pageSize = null,
            [FromQuery] Guid? companyId = null,
            [FromQuery] int? userId = null,
            CancellationToken ct = default)
        {
            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userIdFromToken, PermissionConstants.TalentAcquisition.PanelMasterManage, ct))
                throw new SecurityException("You do not have permission.");

            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;
            int branchId= _user.BranchId();
            short? resolvedBranchTd = branchId>0?(short?)branchId: null;
            if (isSuperAdmin)
            {
                if (!companyId.HasValue || companyId == Guid.Empty)
                    return BadRequest("SuperAdmin must specify a valid companyId.");

                resolvedCompanyId = companyId.Value;
                resolvedBranchTd = null;
            }
            else
            {
                if (companyId.HasValue)
                    return Forbid("You are not allowed to specify companyId manually.");

                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) ||
                    !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");
            }

            var result = await _panelService.GetPanelUsersByRoleAsync(
                isPrimary,
                isSecondary,
                resolvedCompanyId,
                resolvedBranchTd,
                searchText,
                pageNo,
                pageSize,
                userId,
                ct);

            if (result == null || !result.Items.Any())
            {
                if (userId.HasValue)
                    return NotFound($"User with id {userId.Value} not found in the specified panel roles.");

                return NotFound("No users found for the given panel member roles.");
            }

            AppLogger.Info($"Fetched {result.TotalCount} panel users for CompanyId={resolvedCompanyId}, FilterUserId={userId}");
            return Ok(result);
        }
    }
}
