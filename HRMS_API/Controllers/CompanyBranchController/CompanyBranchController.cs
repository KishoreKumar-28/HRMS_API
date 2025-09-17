using HRMS_Application.Interfaces.CompanyBranch;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.CompanyBranchController
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyBranchController : ControllerBase
    {
        private readonly ICompanyBranchService _service;
        private readonly CurrentUserAccessor _user;

        public CompanyBranchController(ICompanyBranchService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] Guid? companyId, [FromQuery] short? branchId, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {           
            var branches = await _service.GetBranches(companyId, branchId, pageNo, pageSize);
            if (branches == null)
            {
                return NotFound("No branch found.");
            }
            return Ok(branches);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromQuery] string branchName, CancellationToken cancellationToken = default)
        {
            if (String.IsNullOrEmpty(branchName))
            {
                return BadRequest("Invalid branch data.");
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
            await _service.AddBranch(companyId, branchName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromQuery] short branchId, [FromQuery] string branchName, CancellationToken cancellationToken = default)
        {
            if (branchId <= 0 || String.IsNullOrEmpty(branchName))
            {
                return BadRequest("Invalid branch data.");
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
            await _service.UpdateBranch(branchId, companyId, branchName, userId);
            return Ok();
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] short branchId, CancellationToken cancellationToken = default)
        {
            if (branchId <= 0)
            {
                return BadRequest("Invalid branchId.");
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
            await _service.DeleteBranch(branchId, userId, companyId);
            return NoContent();
        }
    }
}
