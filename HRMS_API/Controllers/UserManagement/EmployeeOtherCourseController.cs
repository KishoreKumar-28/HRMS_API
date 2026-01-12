using HRMS_Application.Interfaces.Permissions;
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

namespace HRMS_API.Controllers.UserManagement
{
    /// <summary>
    /// API endpoints for managing employee other course records.
    /// </summary>
    /// <remarks>
    /// Endpoints require authentication and return standard HTTP status codes:
    /// 200 for success, 400 for bad requests, 401 for unauthorized, 404 for not found, and 500 for internal errors.
    /// </remarks>
    [Authorize]
    [Route("api/employee-other-course")]
    [ApiController]
    public class EmployeeOtherCourseController : ControllerBase
    {
        private readonly IEmployeeOtherCourseService _employeeOtherCourseService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        /// <summary>
        /// Initializes a new instance of the EmployeeOtherCourseController.
        /// </summary>
        /// <param name="employeeOtherCourseService">Service for employee other course operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        ///  <param name="options">Accessor for current user information.</param>
        ///   <param name="permissionValidator">Accessor for current user information.</param>
        public EmployeeOtherCourseController(IEmployeeOtherCourseService employeeOtherCourseService, CurrentUserAccessor user, IOptions<PermissionSettings> options, IUserPermissionValidator permissionValidator)
        {
            _employeeOtherCourseService = employeeOtherCourseService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
        }
        /// <summary>
        /// Gets a paged list of employee other course records with optional filters (userId, isActive).
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        ///  <param name="employeeOtherCourseId">Cancellation token.</param>
        ///   <param name="targetUserId">Cancellation token.</param>
        ///  <param name="searchText">Cancellation token.</param>
        /// <param name="isActive">Optional active status filter.</param>
        /// <param name="pageNo">Page number (default 1).</param>
        /// <param name="pageSize">Page size (default 10).</param>
        /// <returns>
        /// 200 OK with paged employee other course list, 400 BadRequest if parameters are invalid, 401 Unauthorized if user is invalid.
        /// </returns>

        [HttpGet("get-all-employee-other-courses")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeeOtherCourseList(
     CancellationToken ct,
     int? employeeOtherCourseId = null,
     int? targetUserId = null,
     bool? isActive = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10)
        {
            if (pageNo <= 0)
                return BadRequest("pageNo must be greater than zero.");

            if (pageSize <= 0)
                return BadRequest("pageSize must be greater than zero.");

            var callerUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (callerUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            PagedResult<EmployeeOtherCourseDto> result;

            // HR flow
            if (await _user.HasPermissionAsync(callerUserId, PermissionConstants.UserManagement.UserProfileViewCompany, ct))
            {
                result = await _employeeOtherCourseService.GetEmployeeOtherCoursesAsync(
                    callerUserId,
                    targetUserId,
                    employeeOtherCourseId,
                    isActive,
                    searchText,
                    pageNo,
                    pageSize,
                    companyId,
                    branchId,
                    ct);
            }
            // User flow
            else if (await _user.HasPermissionAsync(callerUserId, PermissionConstants.UserManagement.UserProfileViewSelf, ct))
            {
                result = await _employeeOtherCourseService.GetEmployeeOtherCoursesAsync(
                    callerUserId,
                    callerUserId,
                    employeeOtherCourseId,
                    isActive,
                    searchText,
                    pageNo,
                    pageSize,
                    companyId,
                    branchId,
                    ct);
            }
            else
            {
                return Forbid("You do not have permission to view these records.");
            }

            AppLogger.Info($"[Controller] UserId={callerUserId} fetched employee other courses. Count={result.Items.Count()}");
            return Ok(result);
        }



        /// <summary>
        /// Creates a new employee other course record for the current user.
        /// </summary>
        /// <param name="dto">Employee other course transfer object.</param>
        ///   /// <param name="cancellationToken">Employee other course transfer object.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 500 InternalServerError on failure.
        /// </returns>
        [HttpPost("create")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddEmployeeOtherCourse([FromBody] EmployeeOtherCourseInDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            // SuperAdmin check — can only create their own record
            if (dto.UserId.HasValue && await _permissionValidator.IsSuperAdmin(dto.UserId.Value))
            {
                if (dto.UserId != userId)
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });

                await _employeeOtherCourseService.CreateEmployeeOtherCourseAsync(dto, userId, cancellationToken);
                return StatusCode(StatusCodes.Status201Created);
            }

            // HR permission — can create any employee record
            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreate))
            {
                await _employeeOtherCourseService.CreateEmployeeOtherCourseAsync(dto, userId, cancellationToken);
                return StatusCode(StatusCodes.Status201Created);
            }

            // Regular user — can create only their own record
            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileCreateSelf))
            {
                if (dto.UserId != userId)
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You are not allowed to create another user's record." });

                await _employeeOtherCourseService.CreateEmployeeOtherCourseAsync(dto, userId, cancellationToken);
                return StatusCode(StatusCodes.Status201Created);
            }

            // Forbidden for all others
            return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission to create this record." });
        }


        /// <summary>
        /// Updates an existing employee other course record for the current user.
        /// </summary>
        /// <param name="dto">Employee other course update transfer object.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>
        /// 200 OK on success, 400 BadRequest if input is invalid, 401 Unauthorized if user is invalid, 404 NotFound if record not found, 500 InternalServerError on failure.
        /// </returns>
        [HttpPut("update")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEmployeeOtherCourse([FromBody] EmployeeOtherCourseUpdateDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            // SuperAdmin check — can only update their own record
            if (dto.UserId.HasValue && await _permissionValidator.IsSuperAdmin(dto.UserId.Value))
            {
                if (dto.UserId != userId)
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });

                await _employeeOtherCourseService.UpdateEmployeeOtherCourseAsync(dto, userId, cancellationToken);
                return StatusCode(StatusCodes.Status201Created);
            }

            // HR permission — can update any employee record
            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate))
            {
                await _employeeOtherCourseService.UpdateEmployeeOtherCourseAsync(dto, userId, cancellationToken);
                return Ok("Employee other course updated successfully.");
            }

            // Regular user — can update only their own record
            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdateSelf))
            {
                if (dto.UserId != userId)
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You are not allowed to update another user's record." });

                await _employeeOtherCourseService.UpdateEmployeeOtherCourseAsync(dto, userId, cancellationToken);
                return Ok("Employee other course updated successfully.");
            }

            // Forbidden for all others
            return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission to update this record." });
        }

        /// <summary>
        /// Deletes (soft delete) an employee other course record by ID.
        /// </summary>
        /// <param name="id">ID of the employee other course record to delete. Must be greater than zero.</param>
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
        public async Task<IActionResult> DeleteEmployeeOtherCourse(
             int id,
             [FromQuery] string reason,
             CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentNullException(nameof(id));

            if (string.IsNullOrWhiteSpace(reason))
                return BadRequest("Reason is required for deletion.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            // Only HR or owner can delete
            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDelete, ct) ||
                await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileDeleteSelf, ct))
            {
                var result = await _employeeOtherCourseService.DeleteEmployeeOtherCourseAsync(id, userId, reason, ct);
                return result
                    ? Ok("Employee other course deleted successfully.")
                    : StatusCode(500, "Delete failed.");
            }

            return Forbid("You do not have permission to delete this record.");
        }
        /// <summary>
        /// Approves or rejects an employee other course record by ID.
        /// </summary>
        /// HR use
        [HttpPatch("EmployeeOtherCourse/status")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateEmployeeOtherCourseStatus(
            [FromQuery] int courseId,
            [FromQuery] int statusId,
            CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
                return BadRequest("Invalid statusId.");

            var userId = _user.UserIdInt();

            if (await _user.HasPermissionAsync(userId, PermissionConstants.UserManagement.UserProfileUpdate, cancellationToken))
            {
                await _employeeOtherCourseService.UpdateEmployeeOtherCourseStatus(courseId, statusId, userId, cancellationToken);
            }

            return Ok();
        }

    }
}
