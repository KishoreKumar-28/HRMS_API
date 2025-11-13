using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Talent_Acquistion
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PanelMemberController : ControllerBase
    {
        private readonly IPanelMembersService _panelService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options; 

        public PanelMemberController(
            IPanelMembersService panelService,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options)
        {
            _panelService = panelService;
            _user = user;
            _options = options.Value;
        }

        /// <summary>
        /// Retrieves a list of panel members.
        /// </summary>
        /// <param name="includeInactive">If true, includes inactive panel members as well.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>List of panel members.</returns>
        [Authorize]
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetPanelMembers(
     [FromQuery] bool includeInactive = false,
     [FromQuery] bool isPrimary = false,
     [FromQuery] bool isSecondary = false,
     CancellationToken ct = default)
        {
            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _panelService.GetPanelMembersAsync(includeInactive, isPrimary, isSecondary, ct);

            if (result == null || !result.Any())
                return NotFound("No panel members found.");

            return Ok(result);
        }


        /// <summary>
        /// Adds a new panel member. If an active record exists, it will be deactivated before creating the new one.
        /// </summary>
        /// <param name="dto">Panel member details (primary and secondary members).</param>
        /// <param name="ct">Cancellation token.</param>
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

           
            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters, ct))
                throw new SecurityException("You do not have permission.");

            
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            var isSuperAdminUser = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;

            if (isSuperAdminUser)
            {
                
                if (dto.CompanyId == null || dto.CompanyId == Guid.Empty)
                    return BadRequest("SuperAdmin must specify a valid companyId.");

                resolvedCompanyId = dto.CompanyId.Value;
            }
            else
            {
                
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");

              
                if (dto.CompanyId != null && dto.CompanyId != Guid.Empty && dto.CompanyId != resolvedCompanyId)
                    return Forbid("You are not allowed to specify a different companyId.");

                
                if (dto.CompanyId == null || dto.CompanyId == Guid.Empty)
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
            return StatusCode(StatusCodes.Status201Created, "Panel member added successfully.");
        }





        /// <summary>
        /// Updates a panel member by Id. Deactivates the old record and creates a new active record.
        /// </summary>
        /// <param name="id">Panel member Id to update.</param>
        /// <param name="dto">Updated panel member details.</param>
        /// <param name="ct">Cancellation token.</param>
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

            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters, ct))
                throw new SecurityException("You do not have permission.");

            var updated = await _panelService.UpdatePanelMemberAsync(id, dto.PrimaryMembers, dto.SecondaryMembers, userId, ct);
            if (!updated)
                return NotFound($"Panel member with Id={id} not found.");

            return Ok("Panel member updated successfully.");
        }

        /// <summary>
        /// Deletes (soft delete) a panel member by Id. Marks the record as inactive.
        /// </summary>
        /// <param name="id">Panel member Id to delete.</param>
        /// <param name="ct">Cancellation token.</param>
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

            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters, ct))
                throw new SecurityException("You do not have permission.");

            var deleted = await _panelService.DeletePanelMemberAsync(id, userId, ct);
            if (!deleted)
                return NotFound($"Panel member with Id={id} not found.");

            return NoContent();
        }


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

            if (!await _user.HasPermissionAsync(userIdFromToken, _options.GlobalMasters.GlobalManageMasters, ct))
                throw new SecurityException("You do not have permission.");

            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            var isSuperAdminUser = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);
            Guid resolvedCompanyId;

            if (isSuperAdminUser)
            {
                if (!companyId.HasValue || companyId.Value == Guid.Empty)
                    return BadRequest("SuperAdmin must specify a valid companyId.");

                resolvedCompanyId = companyId.Value;
            }
            else
            {
                if (companyId.HasValue)
                    return Forbid("You are not allowed to specify companyId manually.");

                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");
            }

            var result = await _panelService.GetPanelUsersByRoleAsync(
                isPrimary,
                isSecondary,
                resolvedCompanyId,
                searchText,
                pageNo,
                pageSize,
                userId,   // <-- pass the userId here
                ct
            );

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
