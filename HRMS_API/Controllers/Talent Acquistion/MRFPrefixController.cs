using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.Talent_Acquistion
{
    [Authorize]
    [Route("api/mrf-prefix")]
    [ApiController]
    public class MrfPrefixController : ControllerBase
    {
        private readonly IMRFPrefixService _mrfPrefixService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;

        public MrfPrefixController(
            IMRFPrefixService mrfPrefixService,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options,
            IUserPermissionValidator permissionValidator)
        {
            _mrfPrefixService = mrfPrefixService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateMrfPrefix([FromBody] MrfPrefixInDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (dto == null)
                return BadRequest("Invalid MRF prefix data.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
                return await CreateMrfPrefixAsync(dto, ct);

            if (await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.MRFPrefixManage, ct))
            {
                if (dto.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only create prefixes for your own company.");

                return await CreateMrfPrefixAsync(dto, ct);
            }

            throw new ForbiddenException("You do not have permission to create MRF prefixes.");
        }

        private async Task<IActionResult> CreateMrfPrefixAsync(MrfPrefixInDto dto, CancellationToken ct)
        {
            var result = await _mrfPrefixService.CreatePrefixAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "MRF prefix created successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to create MRF prefix.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateMrfPrefix([FromBody] MrfPrefixInDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (dto == null)
                return BadRequest("Invalid MRF prefix data.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
                return await UpdateMrfPrefixAsync(dto, ct);

            if (await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.MRFPrefixManage, ct))
            {
                if (dto.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update prefixes for your own company.");

                return await UpdateMrfPrefixAsync(dto, ct);
            }

            throw new ForbiddenException("You do not have permission to update MRF prefixes.");
        }

        private async Task<IActionResult> UpdateMrfPrefixAsync(MrfPrefixInDto dto, CancellationToken ct)
        {
            var result = await _mrfPrefixService.UpdatePrefixAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status200OK, "MRF prefix updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to update MRF prefix.");
        }

        [HttpDelete("delete/{prefixId}")]
        public async Task<IActionResult> DeleteMrfPrefix(int prefixId, string? reason, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
                return await DeleteMrfPrefixAsync(prefixId, reason, ct);

            if (await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.MRFPrefixManage, ct))
            {
                var dto = await _mrfPrefixService.GetPrefixByIdAsync(prefixId, ct);
                if (dto == null)
                    return NotFound($"MRF prefix {prefixId} not found.");

                if (dto.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only delete prefixes for your own company.");

                return await DeleteMrfPrefixAsync(prefixId, reason, ct);
            }

            throw new ForbiddenException("You do not have permission to delete MRF prefixes.");
        }

        private async Task<IActionResult> DeleteMrfPrefixAsync(int prefixId, string? reason, CancellationToken ct)
        {
            var result = await _mrfPrefixService.DeletePrefixAsync(prefixId, reason, ct);
            return result
                ? Ok("MRF prefix deleted successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete MRF prefix.");
        }

        [HttpGet("get-list-paged")]
        public async Task<IActionResult> GetMrfPrefixesPaged(
            string? searchText,
            Guid? companyId,
            bool? isActive,
            int? pageNo,
            int? pageSize,
            CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            var loggedCompanyId = _user.CompanyId();

            if (await _permissionValidator.IsSuperAdmin(userId, ct))
                return Ok(await _mrfPrefixService.GetPrefixesPagedAsync(searchText, companyId, isActive, pageNo, pageSize, ct));

            if (await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.MRFPrefixManage, ct))
                return Ok(await _mrfPrefixService.GetPrefixesPagedAsync(searchText, loggedCompanyId, isActive, pageNo, pageSize, ct));

            throw new ForbiddenException("You do not have permission to view MRF prefixes.");
        }
    }
}
