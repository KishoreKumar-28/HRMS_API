using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.Threading;

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing employee family records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/employee-family")]
    [ApiController]
    public class EmployeeFamilyController : ControllerBase
    {
        private readonly IEmployeeFamilyService _employeeFamilyService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        /// <summary>
        /// Initializes a new instance of the EmployeeFamilyController.
        /// </summary>
        /// <param name="employeeFamilyService">Service for employee family operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        ///  <param name="options">Accessor for current user information.</param>
        ///  <param name="permissionValidator">Accessor for current user information.</param>

        public EmployeeFamilyController(IEmployeeFamilyService employeeFamilyService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator permissionValidator)
        {
            _employeeFamilyService = employeeFamilyService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
        }
        /// <summary>
        /// Gets a paged list of employee family records with optional filters (userId, isActive).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="employeeFamilyId">Optional employee family ID filter. Must be greater than zero if provided.</param>
        /// <param name="userId">Optional user ID filter. Must be greater than zero if provided.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="searchText">Optional search text for filtering records.</param>
        /// <param name="pageNo">Page number (default 1).</param>
        /// <param name="pageSize">Page size (default 10).</param>
        /// <returns>
        /// 200 OK with paged employee family list, 400 BadRequest if parameters are invalid, 401 Unauthorized if user is invalid.
        /// </returns>
        [HttpGet("get-gll-employee-families")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeeFamilyList(
        CancellationToken ct,
        int? employeeFamilyId = null,
        int? userId = null,
        bool? isActive = null,
        string? searchText = null,
        int pageNo = 1,
        int pageSize = 10)
        {

            if (userId.HasValue && userId <= 0)
                return BadRequest("userId must be greater than zero.");
            if (pageNo <= 0)
                return BadRequest("pageNo must be greater than zero.");
            if (pageSize <= 0)
                return BadRequest("pageSize must be greater than zero.");


            var loggedInUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (loggedInUserId <= 0)
                return Unauthorized("Invalid or missing User ID in token.");


            if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {

                var result = await _employeeFamilyService.GetEmployeeFamiliesAsync(
                    loggedInUserId,
                    userId,
                    employeeFamilyId,
                    isActive,
                    searchText,
                    pageNo,
                    pageSize,
                    companyId,
                    branchId,
                    ct);

                return Ok(result);
            }
            else if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                // Basic user → only own data
                var result = await _employeeFamilyService.GetEmployeeFamiliesAsync(
                    loggedInUserId,
                    loggedInUserId, // same as target
                    employeeFamilyId,
                    isActive,
                    searchText,
                    pageNo,
                    pageSize,
                    companyId,
                    branchId,
                    ct);

                return Ok(result);
            }

            return Forbid();
        }

        /// <summary>
        /// Creates a new employee family record for the current user.
        /// </summary>
        /// <param name="dto">Employee family transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateEmployeeFamilyAsync([FromBody] EmployeeFamilyInDto dto, CancellationToken ct)
        {
            if (dto == null)
                return BadRequest("Invalid input.");

            var loggedInUserId = _user.UserIdInt();
            if (loggedInUserId <= 0)
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                
                if (await _permissionValidator.IsSuperAdmin(loggedInUserId))
                {
                    await _employeeFamilyService.CreateEmployeeFamilyAsync(dto, loggedInUserId, ct);
                    return StatusCode(StatusCodes.Status201Created);
                }

              
                if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.UserManagement.UserProfileCreate))
                {
                    await _employeeFamilyService.CreateEmployeeFamilyAsync(dto, loggedInUserId, ct);
                    return StatusCode(StatusCodes.Status201Created);
                }

                if (await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.UserManagement.UserProfileCreateSelf) &&
                    dto.UserId == loggedInUserId)
                {
                    await _employeeFamilyService.CreateEmployeeFamilyAsync(dto, loggedInUserId, ct);
                    return StatusCode(StatusCodes.Status201Created);
                }

                
                return Forbid();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Internal server error: {ex.Message}");
            }
        }



        /// <summary>
        /// Updates an existing employee family record for the current user.
        /// </summary>
        /// <param name="dto">Employee family update transfer object.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEmployeeFamilyAsync([FromBody] EmployeeFamilyUpdateDto dto, CancellationToken ct)
        {
            if (dto == null)
                return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            // SuperAdmin check — can only update their own record
            if (await _permissionValidator.IsSuperAdmin(dto.UserId))
            {
                if (dto.UserId != userId)
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });

                await _employeeFamilyService.UpdateEmployeeFamilyAsync(dto, userId, ct);
                return StatusCode(StatusCodes.Status201Created);
            }

            // HR permission — can update any employee's family record
            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, ct))
            {
                await _employeeFamilyService.UpdateEmployeeFamilyAsync(dto, userId, ct);
                return Ok("Employee family record updated successfully.");
            }

            // Regular user — can update only their own record
            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdateSelf, ct))
            {
                if (dto.UserId != userId)
                    return Forbid("You are not allowed to update another user's family record.");

                await _employeeFamilyService.UpdateEmployeeFamilyAsync(dto, userId, ct);
                return Ok("Employee family record updated successfully.");
            }

            // Forbidden for all others
            return Forbid("You do not have permission to update this record.");
        }



        /// <summary>
        /// Deletes (soft delete) an employee family record by ID.
        /// </summary>
        /// <param name="id">ID of the employee family record to delete. Must be greater than zero.</param>
       
        /// <param name="reason">Reason for deletion.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if id or deletedBy is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
        [HttpDelete("delete/{id}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteEmployeeFamily(int id, [FromQuery] string reason, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Invalid id.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            if (await _user.HasPermissionAsync(userIdFromToken, PermissionConstants.UserManagement.UserProfileDelete, ct) ||
                await _user.HasPermissionAsync(userIdFromToken, PermissionConstants.UserManagement.UserProfileDeleteSelf, ct))
            {
                var result = await _employeeFamilyService.DeleteEmployeeFamilyAsync(id, userIdFromToken, reason, ct);
                return result
                    ? Ok("Employee family record deleted successfully.")
                    : StatusCode(500, "Delete failed.");
            }

            return Forbid("You do not have permission to delete employee family records.");
        }

        /// <summary>
        ///  Approves  an employee family record by ID.
        /// </summary>
        // HR use
        [HttpPatch("EmployeeFamily/status")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEmployeeFamilyStatus(
            [FromQuery] int familyId,
            [FromQuery] int statusId,
            CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
                return BadRequest("Invalid statusId.");

            var userId = _user.UserIdInt();

            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, cancellationToken))
            {
                await _employeeFamilyService.UpdateEmployeeFamilyStatus(familyId, statusId, userId, cancellationToken);
            }

            return Ok();
        }


    }
}

