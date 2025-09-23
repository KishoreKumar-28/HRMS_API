using HRMS_Application.Interfaces.UserManagement.EmployeeBankInfoService;
using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement.EmployeeBankInfoController
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeBankInfoController : ControllerBase
    {
        private readonly IEmployeeBankInfoService _service;
        private readonly CurrentUserAccessor _user;

        public EmployeeBankInfoController(IEmployeeBankInfoService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost()]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] EmployeeBankInfoDto dto, CancellationToken cancellationToken = default)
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
            await _service.AddEmployeeBankInfo(dto, userId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]        
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] EmployeeBankInfoDto dto, CancellationToken cancellationToken = default)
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
            await _service.UpdateEmployeeBankInfo(dto, userId, cancellationToken);
            return Ok();
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? bankInfoId = null, int pageNumber = 1, int pageSize = 10,  CancellationToken cancellationToken = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var result = await _service.GetEmployeeBankInfosAsync(userId, bankInfoId, pageNumber, pageSize, cancellationToken);
            return Ok(result);
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] int bankInfoId, CancellationToken cancellationToken = default)
        {
            if (bankInfoId <= 0)
            {
                return BadRequest("Invalid bankInfoId");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            await _service.DeleteEmployeeBankInfo(bankInfoId, userId, cancellationToken);
            return StatusCode(StatusCodes.Status204NoContent);
        }

        [HttpPatch("status")]
        [Authorize(Roles = "HR Manager")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus([FromQuery] int bankInfoId, [FromQuery] int statusId, CancellationToken cancellationToken = default)
        {
            if (bankInfoId <= 0)
            {
                return BadRequest("Invalid bankInfoId");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            await _service.UpdateEmployeeBankStatus(bankInfoId, statusId, userId, cancellationToken);
            return Ok();
        }

        [Authorize(Roles = "HR Manager")]
        [HttpGet("by-status")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByStatus([FromQuery] int? bankInfoId, [FromQuery] int statusId, CancellationToken cancellationToken = default)
        {
            if (statusId <= 0)
            {
                return BadRequest("Invalid statusId");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var result = await _service.GetEmployeeBanksByStatus(bankInfoId, statusId, userId, cancellationToken);
            return Ok(result);
        }
    }
}
