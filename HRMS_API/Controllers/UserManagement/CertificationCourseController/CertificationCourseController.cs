using HRMS_Application.Interfaces.UserManagement.CertificationCourse;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HRMS_API.Controllers.CertificationCourseController
{
    [Authorize]
    [Route("api/certificationcourse")]
    [ApiController]
    public class CertificationCourseController : ControllerBase
    {
        private readonly ICertificationCourseService _service;
        private readonly CurrentUserAccessor _user;

        public CertificationCourseController(ICertificationCourseService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Add certificate by HR
        /// </summary>
        [HttpPost("hr")]
        [Authorize(Policy = "create.hr")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCertificateByHr([FromBody] CertificationCourseDto dto, CancellationToken cancellationToken = default)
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

            await _service.AddCertificationCourse(dto, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Add certificate by Own User
        /// </summary>
        [HttpPost("user")]
        [Authorize(Policy = "create.own")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCertificateByUser([FromBody] CertificationCourseDto dto, CancellationToken cancellationToken = default)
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

            await _service.AddCertificationCourse(dto, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        
        /// <summary>
        /// Update certificate by Own User
        /// </summary>
        [HttpPut("user")]
        [Authorize(Policy = "create.own")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCertificateByUser([FromBody] CertificationCourseDto dto, CancellationToken cancellationToken = default)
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

            await _service.UpdateCertificationCourse(dto, userId);
            return Ok();
        }

        /// <summary>
        /// Get certificate by Own User
        /// </summary>
        [HttpGet("user")]
        [Authorize(Policy = "create.own")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? courseId, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {            
            var userId = _user.UserIdInt();

            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var certificate = await _service.GetCertificationCourses(userId, courseId, pageNo, pageSize);
            return Ok(certificate);
        }
        
        
        /// <summary>
        /// Delete certificate by User
        /// </summary>

        [HttpDelete("user")]
        [Authorize(Policy = "create.own")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteByUser([FromQuery] int courseId, CancellationToken cancellationToken = default)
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

            await _service.DeleteCertificationCourse(courseId, userId);
            return NoContent();
        }

        /// <summary>
        /// patch certification status by HR
        /// </summary>

        // HR use
        [HttpPatch("status")]
        [Authorize(Policy = "create.hr")]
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
            await _service.UpdateCertificationCourseStatus(courseId, statusId, _user.UserIdInt(), cancellationToken);
            return Ok();
        }

        /// <summary>
        /// Get certification list by status and user's by HR
        /// </summary>

        [HttpGet("by-status")]
        [Authorize(Policy = "create.hr")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCertificateCourseByStatus([FromQuery] int? courseId, [FromQuery]int? statusId, [FromQuery] int? userId, int? pageNo = 1, int? pageSize = 10, CancellationToken cancellationToken = default)
        {           
            var data = await _service.GetCertificationCoursesByStatusQueryable(courseId, statusId, _user.UserIdInt(), userId, pageNo, pageSize);
            return Ok(data);
        }

    }
}
