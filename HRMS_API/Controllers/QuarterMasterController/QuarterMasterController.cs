using HRMS_Application.Interfaces.QuarterMasterService;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.QuarterMasterController
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class QuarterMasterController : ControllerBase
    {
        private readonly IQuarterMasterService _service;
        private readonly CurrentUserAccessor _user;

        public QuarterMasterController(IQuarterMasterService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost]        
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] HRMS_Domain.Models.DTOs.QuarterMaster.QuarterMasterDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.FromMonth) || string.IsNullOrWhiteSpace(dto.EndMonth))
            {
                return BadRequest("Invalid quarter data.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }
            await _service.AddQuarter(dto, userId, companyId, cancellationToken);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] int? qId, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }
            var quarters = await _service.GetQuarters(companyId, qId, pageNo, pageSize, cancellationToken);
            if (quarters == null)
            {
                return NotFound("No quarter found.");
            }
            return Ok(quarters);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] HRMS_Domain.Models.DTOs.QuarterMaster.QuarterMasterDto dto, CancellationToken cancellationToken = default)
        {
            if (dto == null || dto.Qid <= 0 || string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.FromMonth) || string.IsNullOrWhiteSpace(dto.EndMonth))
            {
                return BadRequest("Invalid quarter data.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }
            await _service.UpdateQuarter(dto, userId, companyId, cancellationToken);
            return NoContent();
        }

        [HttpDelete("{qId}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int qId, CancellationToken cancellationToken = default)
        {
            if (qId <= 0)
            {
                return BadRequest("Invalid quarter ID.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }
            await _service.DeleteQuarter(qId, userId, companyId, cancellationToken);
            return NoContent();
        }
    }
}
