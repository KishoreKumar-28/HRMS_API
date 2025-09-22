using HRMS_Application.Interfaces.UserManagement.EmployeeReferenceService;
using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement.EmployeeReferenceController
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeReferenceController : ControllerBase
    {
        private readonly IEmployeeReferenceService _service;
        private readonly CurrentUserAccessor _user;

        public EmployeeReferenceController(IEmployeeReferenceService service, CurrentUserAccessor user)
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
        public async Task<IActionResult> Add([FromBody] EmployeeReferenceDto dto, CancellationToken cancellationToken)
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
            await _service.AddEmployeeReference(dto, userId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] EmployeeReferenceDto dto, CancellationToken cancellationToken)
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
            await _service.UpdateEmployeeReference(dto, userId, cancellationToken);
            return Ok();
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? referenceId = null, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var result = await _service.GetEmployeeReferences(userId, referenceId, pageNumber, pageSize, cancellationToken);
            return Ok(result);
        }

        [HttpDelete("{referenceId}")]
        [Authorize]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int referenceId, CancellationToken cancellationToken = default)
        {
            if (referenceId <= 0)
            {
                throw new ArgumentNullException(nameof(referenceId));
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            await _service.DeleteEmployeeReference(referenceId, userId, cancellationToken);
            return NoContent();
        }

        // HR use
        [HttpPatch("status")]
        [Authorize(Roles = "HR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus([FromQuery] int referenceId, [FromQuery] int statusId, CancellationToken cancellationToken = default)
        {
            if (referenceId <= 0)
            {
                throw new ArgumentException("ReferenceId must be greater than zero", nameof(referenceId));
            }
            if (statusId <= 0)
            {
                throw new ArgumentException("StatusId must be greater than zero", nameof(statusId));
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            await _service.UpdateEmployeeReferenceStatus(referenceId, statusId, userId, cancellationToken);
            return Ok();
        }

        // HR use
        [HttpGet("by-status")]
        [Authorize(Roles = "HR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEmployeeReferenceByStatus([FromQuery] int? referenceId, [FromQuery]int statusId, CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
            {
                throw new ArgumentException("StatusId must be greater than zero", nameof(statusId));
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var result = await _service.GetEmployeeReferenceByStatus(referenceId, statusId, userId, cancellationToken);
            return Ok(result);
        }
    }
}
