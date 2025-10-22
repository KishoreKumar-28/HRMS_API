using HRMS_Application.Interfaces.Auth;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.CertificationCourse;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.CertificationCourseController
{
    /// <summary>
    /// Controller for managing certification courses for users, including add, update, get, delete, and status patch operations.
    /// </summary>
    [Authorize]
    [Route("api/certificationcourse")]
    [ApiController]
    public class CertificationCourseController : ControllerBase
    {
        private readonly ICertificationCourseService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options; 
        /// <summary>
        /// Validator for user permissions.
        /// </summary>
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificationCourseController"/> class.
        /// </summary>
        /// <param name="service">Service for certification course operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings options.</param>
        /// <param name="userPermissionValidator">Validator for user permissions.</param>
        /// <param name="userManagementService">Service for user management operations.</param>
        public CertificationCourseController(
            ICertificationCourseService service,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options,
            IUserPermissionValidator userPermissionValidator,
            IUserManagementService userManagementService)
        {
            _service = service;
            _user = user;
            _options = options.Value;
            _permissionValidator = userPermissionValidator;
            _userManagementService = userManagementService;
        }

        /// <summary>
        /// Add certificate by own User as well as Hr
        /// </summary>
        [HttpPost]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCertificate([FromBody] CertificationCourseDto dto, CancellationToken cancellationToken = default)
        {
            var tokenUserId = _user.UserIdInt();
            if (tokenUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (dto.UserId <= 0)
            {
                return BadRequest("UserId is required in the request body.");
            }


            if (await _permissionValidator.IsSuperAdmin(dto.UserId))
            {
                if(dto.UserId != tokenUserId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });
                }
                await _service.AddCertificationCourse(dto, tokenUserId);
                return StatusCode(StatusCodes.Status201Created);
            }

            else if (await _user.HasPermissionAsync(tokenUserId, _options.UserManagement.ManageHr))
            {
                await _service.AddCertificationCourse(dto, tokenUserId);
            }
            else if (await _user.HasPermissionAsync(tokenUserId, _options.UserManagement.ViewOwn))
            {
                if (dto.UserId != tokenUserId)
                {
                    return Forbid("You are not allowed to add certifications for other users.");
                }

                await _service.AddCertificationCourse(dto, tokenUserId);
            }
            else
            {
                return Forbid("You do not have permission to perform this action.");
            }

            return StatusCode(StatusCodes.Status201Created);
        }



        /// <summary>
        /// Update certificate by own User as well as Hr 
        /// </summary>
        [HttpPut]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]        
        public async Task<IActionResult> UpdateCertificate([FromBody] CertificationCourseDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null)
                return BadRequest("Invalid request payload.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
                        
            if (dto.UserId <= 0)
                return BadRequest("UserId in payload must be a valid positive integer.");

            var companyId = _user.CompanyId();
            if (await _permissionValidator.IsSuperAdmin(dto.UserId))
            {
                if (dto.UserId != userId)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, new { Message = "You do not have permission" });
                }
                await _service.UpdateCertificationCourse(dto, userId);
                return StatusCode(StatusCodes.Status200OK);
            }

            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, cancellationToken);
                if(targetUser.CompanyId != companyId)
                    throw new ForbiddenException("You can only update certification course data of users for your own company.");

                await _service.UpdateCertificationCourse(dto, userId);
                return Ok("Certification updated successfully.");
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                if (dto.UserId != userId)
                {
                    AppLogger.Warn($"[CertificationController] Unauthorized update attempt. TokenUser={userId}, PayloadUser={dto.UserId}");
                    return Forbid("You are not allowed to update another user's certification.");
                }

                await _service.UpdateCertificationCourse(dto, userId);
                return Ok("Certification updated successfully.");
            }


            AppLogger.Warn($"[CertificationController] Forbidden update attempt by User={userId}");
            return Forbid("You do not have permission to update certification courses.");
        }

        /// <summary>
        /// Get certificate by Own User as well as HR use
        /// </summary>
        [HttpGet]        
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? courseId, [FromQuery] int? targetUserId, [FromQuery] string? searchText, int? pageNo = 1, int? pageSize = 10, CancellationToken cancellationToken = default)
        {            
            var CallerUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            var branchId = (short)_user.BranchId();

            if (CallerUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (companyId == Guid.Empty)
                return Unauthorized("Invalid company information in token.");

            if (branchId <= 0)
                return BadRequest("Branch ID is missing or invalid.");
            

            if (await _user.HasPermissionAsync(CallerUserId, _options.UserManagement.ManageHr , cancellationToken))
            {             
                var data = await _service.GetCertificationCoursesAsync(
                    CallerUserId, courseId, targetUserId, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);
                return Ok(data);
            }

            else if (await _user.HasPermissionAsync(CallerUserId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                // User flow → only their own
                var data = await _service.GetCertificationCoursesAsync(
                    CallerUserId, courseId, null, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);
                return Ok(data);
            }                       
            return Forbid();
        }
        
        
        /// <summary>
        /// Delete certificate by User
        /// </summary>

        [HttpDelete]        
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int courseId, [FromQuery] string reasonText, CancellationToken cancellationToken = default)
        {
            if (courseId <= 0)
            {
                throw new ArgumentNullException(nameof(courseId));
            }

            var userId = _user.UserIdInt();
           
            
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            
            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.DeleteCertificationCourse(courseId, userId, reasonText);
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewOwn, cancellationToken))
            {
                await _service.DeleteCertificationCourse(courseId, userId, reasonText);
            }
            
            return NoContent();
        }

        /// <summary>
        /// patch certification status by HR
        /// </summary>

        // HR use
        [HttpPatch("status")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus([FromQuery] int courseId, [FromQuery] int statusId, CancellationToken cancellationToken = default)
        {                        
            if(statusId <= 0)
            {
                return BadRequest("Invalid statusId.");
            }

            var userId = _user.UserIdInt();

            if (await _permissionValidator.IsSuperAdmin(userId))
            {
                throw new InvalidOperationException("Super admin no need to change the status");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, cancellationToken))
            {
                await _service.UpdateCertificationCourseStatus(courseId, statusId, userId, cancellationToken);
            }
            
            return Ok();
        }       
    }
}
