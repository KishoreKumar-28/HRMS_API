using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.Threading;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class PreviousEmploymentController : ControllerBase
    {
        private readonly IPreviousEmploymentService _previousEmploymentService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        public PreviousEmploymentController(IPreviousEmploymentService previousEmploymentService, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _previousEmploymentService = previousEmploymentService;
            _user = user;
            _options = options.Value;

        }


        /// <summary>
        /// Get previous employment records with filters and pagination
        /// </summary>
        [HttpGet("get-all-previous-employments")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPreviousEmploymentList(
         [FromQuery] int? userId = null,
         [FromQuery] int? previousEmploymentId = null,
         [FromQuery] int? roleId = null,
         [FromQuery] int? designationId = null,
         [FromQuery] bool? isActive = null,
         [FromQuery] string? searchText = null,
         int pageNo = 1,
         int pageSize = 10,
         CancellationToken cancellationToken = default)
        {
            var callerUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (callerUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (userId.HasValue && userId <= 0)
                return BadRequest("userId must be greater than zero.");
            if (roleId.HasValue && roleId <= 0)
                return BadRequest("roleId must be greater than zero.");
            if (designationId.HasValue && designationId <= 0)
                return BadRequest("designationId must be greater than zero.");
            if (pageNo <= 0)
                return BadRequest("pageNo must be greater than zero.");
            if (pageSize <= 0)
                return BadRequest("pageSize must be greater than zero.");

            PagedResult<PreviousEmploymentDto> data;

            if (await _user.HasPermissionAsync(callerUserId, _options.UserManagement.ManageHr, cancellationToken))
            {
                // HR/Admin → access any user within same company/branch
                data = await _previousEmploymentService.GetPreviousEmploymentsAsync(
                    loggedInUserId: callerUserId,
                    userId: userId,
                    previousEmploymentId: previousEmploymentId,
                    roleId: roleId,
                    designationId: designationId,
                    isActive: isActive,
                    searchText: searchText,
                    pageNo: pageNo,
                    pageSize: pageSize,
                    companyId: companyId,
                    branchId: branchId,
                    ct: cancellationToken);
            }
            else if (await _user.HasPermissionAsync(callerUserId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                // Normal user → only their own records
                if (userId.HasValue && userId.Value != callerUserId)
                    return Forbid("You are not allowed to view other users' records.");

                data = await _previousEmploymentService.GetPreviousEmploymentsAsync(
                    loggedInUserId: callerUserId,
                    userId: callerUserId,
                    previousEmploymentId: previousEmploymentId,
                    roleId: roleId,
                    designationId: designationId,
                    isActive: isActive,
                    searchText: searchText,
                    pageNo: pageNo,
                    pageSize: pageSize,
                    companyId: companyId,
                    branchId: branchId,
                    ct: cancellationToken);
            }
            else
            {
                return Forbid();
            }

            return Ok(data);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePreviousEmploymentAsync([FromBody] PreviousEmploymentInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            if (await _user.HasPermissionAsync(userIdFromToken, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId == userIdFromToken)
                {
                    await _previousEmploymentService.CreatePreviousEmploymentAsync(dto, userIdFromToken);
                }
            }
            else if (await _user.HasPermissionAsync(userIdFromToken, _options.UserManagement.ManageHr))
            {
                await _previousEmploymentService.CreatePreviousEmploymentAsync(dto, userIdFromToken);
            }
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdatePreviousEmploymentAsync([FromBody] PreviousEmploymentUpdateDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            if (await _user.HasPermissionAsync(userIdFromToken, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId == userIdFromToken)
                {
                    await _previousEmploymentService.UpdatePreviousEmploymentAsync(dto, userIdFromToken);
                }
            }
            else if (await _user.HasPermissionAsync(userIdFromToken, _options.UserManagement.ManageHr))
            {
                await _previousEmploymentService.UpdatePreviousEmploymentAsync(dto, userIdFromToken);
            }
            return Ok();
        }


        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeletePreviousEmployment(int id, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (id <= 0 || deletedBy <= 0)
                return BadRequest("Invalid id or deletedBy.");

            try
            {
                var result = await _previousEmploymentService.DeletePreviousEmploymentAsync(id, deletedBy, reason, ct);
                return result ? Ok("Previous employment deleted successfully.") : StatusCode(500, "Delete failed.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        /// <summary>
        /// Approves or rejects a previous employment record by ID.
        /// </summary>
        /// HR use
        [HttpPatch("PreviousEmployment/status")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdatePreviousEmploymentStatus(
            [FromQuery] int employmentId,
            [FromQuery] int statusId,
            CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
                return BadRequest("Invalid statusId.");

            var userId = _user.UserIdInt();

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _previousEmploymentService.UpdatePreviousEmploymentStatus(
                    employmentId, statusId, userId, cancellationToken);
            }

            return Ok();
        }

    }
}
