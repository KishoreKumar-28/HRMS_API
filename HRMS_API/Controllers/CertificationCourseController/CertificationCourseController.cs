using HRMS_Application.Interfaces.CertificationCourse;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? courseId, CancellationToken cancellationToken = default)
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

            var certificate = await _service.GetCertificationCourses(userId, courseId);
            return Ok(certificate);
        }

        [HttpDelete]
        [Authorize]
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
        [Authorize]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus([FromQuery] int courseId, [FromQuery] int statusId, CancellationToken cancellationToken = default)
        {
            if (courseId <= 0 || statusId <= 0)
                return BadRequest("Invalid course ID or status ID.");

            var role = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            if (role != "HR")
                return Forbid("Only HR can update the course status.");

            // Get user ID from JWT
            var userIdClaim = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized("Invalid user information in token.");
                
            await _service.UpdateCertificationCourseStatus(courseId, statusId, _user.UserIdInt(), cancellationToken);
            return Ok();
        }

        [Authorize]
        [HttpGet("by-status")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCertificateCourseByStatus([FromQuery] int? courseId, [FromQuery]int statusId, CancellationToken cancellationToken = default)
        {
            if(statusId < 1 || statusId > 3)
            {
                return BadRequest();
            }

            var role = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            if (role != "HR")
                return Forbid("Only HR can view the course status.");

            // Get user ID from JWT
            var userIdClaim = User.FindFirst("uid")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                return Unauthorized("Invalid user information in token.");

            var data = await _service.GetCertificationCoursesByStatus(courseId, statusId, _user.UserIdInt(), cancellationToken);
            return Ok(data);
        }

    }
}
