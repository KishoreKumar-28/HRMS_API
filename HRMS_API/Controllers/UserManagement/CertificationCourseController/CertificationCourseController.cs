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
    [Route("api/[controller]")]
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

        [HttpPost]
        [Authorize]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] CertificationCourseDto dto, CancellationToken cancellationToken = default)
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

        [HttpPut]
        [Authorize]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] CertificationCourseDto dto, CancellationToken cancellationToken = default)
        {
            if(dto == null)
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

        [HttpGet]
        [Authorize]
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

        [HttpDelete]
        [Authorize]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int courseId, CancellationToken cancellationToken = default)
        {
            if(courseId <= 0)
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

        // HR use
        [HttpPatch("status")]
        [Authorize(Roles = "HR Manager")]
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

        [Authorize(Roles = "HR Manager")]
        [HttpGet("by-status")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCertificateCourseByStatus([FromQuery] int? courseId, [FromQuery]int statusId, CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
            {
                return BadRequest("Invalid statusId.");
            }
            var data = await _service.GetCertificationCoursesByStatus(courseId, statusId, _user.UserIdInt(), cancellationToken);
            return Ok(data);
        }

        [HttpGet("all-get's")]
        [Authorize]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCertificationCourses(
    int? userId = null,
    int? statusId = null,
    int? courseId = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
        {
            var result = await _service.GetCertificationCoursesCombined(
                userId, statusId, courseId, pageNo, pageSize, cancellationToken);

            return Ok(result);
        }

    }
}
