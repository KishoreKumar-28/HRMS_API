
using HRMS_Application.Interfaces.UserManagement.IdentificationDetail;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.IdentificationDetail;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using PasswordProtectedChecker;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.IdentificationDetailsController
{
    [Authorize]
    [Route("api/identification")]
    [ApiController]
    public class IdentificationDetailController : ControllerBase
    {
        private readonly IdentificationDetailsService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        public IdentificationDetailController(IdentificationDetailsService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        /// <summary>
        /// Add Identification Details
        /// </summary>
        [HttpPost]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<IActionResult> AddIdentification([FromBody] IdentificationDetailDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0 || dto.UserId <= 0)
                return Unauthorized("Invalid user information in token.");
            
            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreate))
            {
                await _service.AddIdentificationDetail(dto, userId, cancellationToken);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreateSelf))
            {
                if (dto.UserId == userId)
                    await _service.AddIdentificationDetail(dto, userId, cancellationToken);
            }
            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Update Identification Details
        /// </summary>
        [HttpPut]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateIdentification([FromBody] UpdateIdentificationDetailDto dto, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user info in token.");

            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate))
            {         
                await _service.UpdateIdentificationDetailAsync(dto, userId, cancellationToken);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdateSelf))
            {
                if (dto.UserId == userId)
                    await _service.UpdateIdentificationDetailAsync(dto, userId, cancellationToken);
            }

            return Ok();
        }

        /// <summary>
        /// Get Identification Details
        /// </summary>
        [HttpGet]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Get(
     [FromQuery] int? identificationId,
     [FromQuery] int? targetUserId,
     [FromQuery] string? searchText,
     [FromQuery] int? pageNo = 1,
     [FromQuery] int? pageSize = 10,
     CancellationToken cancellationToken = default)
        {
            var callerUserId = _user.UserIdInt();
            if (callerUserId <= 0)
                return Unauthorized("Invalid user info in token.");

            if (await _user.HasPermissionAsync(callerUserId, PermissionConstants.UserManagement.UserProfileViewCompany, cancellationToken))
            {
                var data = await _service.GetIdentificationDetailsAsync(callerUserId, identificationId, targetUserId, searchText, pageNo, pageSize, cancellationToken);
                return Ok(data);
            }
            else if (await _user.HasPermissionAsync(callerUserId, PermissionConstants.UserManagement.UserProfileViewSelf, cancellationToken))
            {
                var data = await _service.GetIdentificationDetailsAsync(callerUserId, identificationId, null, searchText, pageNo, pageSize, cancellationToken);
                return Ok(data);
            }

            return Forbid();
        }


        /// <summary>
        /// Soft delete Identification Detail
        /// </summary>
        [HttpDelete]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete([FromQuery] int identificationId, [FromQuery] string reasonText, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user info in token.");
            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, cancellationToken))
            {
                var result = await _service.DeleteIdentificationDetailAsync(identificationId, userId, reasonText, cancellationToken);
                return result ? Ok("Identification data deleted successfully.") : StatusCode(500, "Failed to delete identification data.");
            }
            throw new ForbiddenException("You do not have permission to delete identification data of users.");

    
        }
    }
}
