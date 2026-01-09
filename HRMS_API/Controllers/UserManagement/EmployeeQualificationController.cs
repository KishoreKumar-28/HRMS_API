using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.Threading;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing employee qualification records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/employee-qualification")]
    [ApiController]
    public class EmployeeQualificationController : ControllerBase
    {
        private readonly IEmployeeQualificationService _employeeQualificationService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeQualificationController"/> class.
        /// </summary>
        /// <param name="employeeQualificationService">Service for managing employee qualifications.</param>
        /// <param name="user">Accessor for the current user context.</param>
        /// <param name="options">Configuration settings for permissions.</param>
        public EmployeeQualificationController(IEmployeeQualificationService employeeQualificationService, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _employeeQualificationService = employeeQualificationService;
            _user = user;
            _options = options.Value;
        }
        /// <summary>
        /// Get Qualification by Own User as well as HR use
        /// </summary>
        /// <summary>
        /// Get employee qualifications with filters and pagination
        /// </summary>
        [HttpGet("get-all-employee-qualifications")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeeQualificationList(
         [FromQuery] int? qualificationId,
         [FromQuery] int? targetUserId,
         [FromQuery] string? searchText,
         int pageNo = 1,
         int pageSize = 10,
         CancellationToken cancellationToken = default)
        {
            var callerUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (callerUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (pageNo <= 0)
                return BadRequest("pageNo must be greater than zero.");
            if (pageSize <= 0)
                return BadRequest("pageSize must be greater than zero.");

            if (await _user.HasPermissionAsync(callerUserId, PermissionConstants.UserManagement.UserProfileViewCompany, cancellationToken))
            {
                
                var data = await _employeeQualificationService.GetEmployeeQualificationsAsync(
                    callerUserId,
                    targetUserId,
                    qualificationId,
                    isActive: null,
                    searchText,
                    pageNo,
                    pageSize,
                    companyId,
                    branchId,
                    cancellationToken);

                return Ok(data);
            }
            else if (await _user.HasPermissionAsync(callerUserId, PermissionConstants.UserManagement.UserProfileViewSelf, cancellationToken))
            {
                
                if (targetUserId.HasValue && targetUserId.Value > 0)
                    return Forbid("You are not allowed to filter by targetUserId.");

                var data = await _employeeQualificationService.GetEmployeeQualificationsAsync(
                    callerUserId,
                    callerUserId,
                    qualificationId,
                    isActive: null,
                    searchText,
                    pageNo,
                    pageSize,
                    companyId,
                    branchId,
                    cancellationToken);

                return Ok(data);
            }

            return Forbid();
        }



        /// <summary>
        /// Add Qualification by own User as well as Hr
        /// </summary>

        [HttpPost("create")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateEmployeeQualificationAsync([FromBody] EmployeeQualificationInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");
            if (await _user.HasPermissionAsync(userIdFromToken, PermissionConstants.UserManagement.UserProfileCreateSelf))
            {
                if (dto.UserId == userIdFromToken)
                {
                    await _employeeQualificationService.CreateEmployeeQualificationAsync(dto, userIdFromToken);
                    return StatusCode(StatusCodes.Status201Created);
                }
            }
            else if (await _user.HasPermissionAsync(userIdFromToken, PermissionConstants.UserManagement.UserProfileCreate))
            {
                await _employeeQualificationService.CreateEmployeeQualificationAsync(dto, userIdFromToken);
                return StatusCode(StatusCodes.Status201Created);
            }
            throw new ForbiddenException("You do not have permission to create employee qualification data of users.");

        }
        /// <summary>
        /// Update Qualification by own User as well as Hr 
        /// </summary>
        [HttpPut("update")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEmployeeQualificationAsync([FromBody] EmployeeQualificationUpdateDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            if (await _user.HasPermissionAsync(userIdFromToken, PermissionConstants.UserManagement.UserProfileUpdateSelf))
            {
                if (dto.UserId == userIdFromToken)
                {
                    await _employeeQualificationService.UpdateEmployeeQualificationAsync(dto, userIdFromToken);
                    return Ok();
                }
            }
            else if (await _user.HasPermissionAsync(userIdFromToken, PermissionConstants.UserManagement.UserProfileUpdate))
            {
                await _employeeQualificationService.UpdateEmployeeQualificationAsync(dto, userIdFromToken);
                return Ok();
            }
            throw new ForbiddenException("You do not have permission to update employee qualification data of users.");

        }
        /// <summary>
        /// Delete Qualification by User
        /// </summary>

        [HttpDelete("delete/{id}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteEmployeeQualification(int id, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (id <= 0 || deletedBy <= 0)
                return BadRequest("Invalid id or deletedBy.");
            var userId = _user.UserIdInt();

            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, ct))
            {
                await _employeeQualificationService.DeleteEmployeeQualificationAsync(id, userId, reason);
                return NoContent();
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDeleteSelf, ct))
            {
                await _employeeQualificationService.DeleteEmployeeQualificationAsync(id, userId, reason);
                return NoContent();
            }
            throw new ForbiddenException("You do not have permission to delete employee qualification data of users.");
        }
        /// <summary>
        /// Approves or rejects an employee qualification record by ID.
        /// </summary>
        /// HR use
        [HttpPatch("EmployeeQualification/status")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEmployeeQualificationStatus(
            [FromQuery] int qualificationId,
            [FromQuery] int statusId,
            CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
                return BadRequest("Invalid statusId.");

            var userId = _user.UserIdInt();

            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, cancellationToken))
            {
                await _employeeQualificationService.UpdateEmployeeQualificationStatus(
                    qualificationId, statusId, userId, cancellationToken);
            }

            return Ok();
        }

    }
}
