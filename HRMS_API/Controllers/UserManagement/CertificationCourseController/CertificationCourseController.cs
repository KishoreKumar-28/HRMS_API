using HRMS_Application.Interfaces.UserManagement.CertificationCourse;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.CertificationCourseController
{
    [Authorize]
    [Route("api/certificationcourse")]
    [ApiController]
    public class CertificationCourseController : ControllerBase
    {
        private readonly ICertificationCourseService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        public CertificationCourseController(ICertificationCourseService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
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
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if(await _user.HasPermissionAsync(userId, _options.UserManagement.ManageCertificationCourse))
            {
                if(dto.UserId == userId)
                {
                    await _service.AddCertificationCourse(dto, userId);
                }                
            }
            else if(await _user.HasPermissionAsync(userId, _options.UserManagement.ViewCertificationCourse))
            {
                await _service.AddCertificationCourse(dto, userId);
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
            {
                throw new ArgumentNullException(nameof(dto));
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewCertificationCourse))
            {
                if (dto.UserId == userId)
                {
                    await _service.UpdateCertificationCourse(dto, userId);
                }
            }
            else if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageCertificationCourse))
            {
                await _service.UpdateCertificationCourse(dto, userId);
            }

            return Ok();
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
        public async Task<IActionResult> Get([FromQuery] int? courseId, [FromQuery] int? targetUserId, [FromQuery] string? searchText, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {            
            var CallerUserId = _user.UserIdInt();

            if (CallerUserId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (await _user.HasPermissionAsync(CallerUserId, _options.UserManagement.ManageCertificationCourse , cancellationToken))
            {             
                var data = await _service.GetCertificationCoursesAsync(
                    CallerUserId, courseId, targetUserId, searchText, pageNo, pageSize, cancellationToken);
                return Ok(data);
            }

            else if (await _user.HasPermissionAsync(CallerUserId, _options.UserManagement.ViewCertificationCourse, cancellationToken))
            {
                // User flow → only their own
                var data = await _service.GetCertificationCoursesAsync(
                    CallerUserId, courseId, null, searchText, pageNo, pageSize, cancellationToken);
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
        public async Task<IActionResult> DeleteByUser([FromQuery] int courseId, [FromQuery] string reasonText, CancellationToken cancellationToken = default)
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

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageCertificationCourse, cancellationToken))
            {
                await _service.DeleteCertificationCourse(courseId, userId, reasonText);
            }

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ViewCertificationCourse, cancellationToken))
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

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageCertificationCourse, cancellationToken))
            {
                await _service.UpdateCertificationCourseStatus(courseId, statusId, userId, cancellationToken);
            }
            
            return Ok();
        }       
    }
}
