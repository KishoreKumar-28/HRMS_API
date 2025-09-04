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
        public async Task<IActionResult> Get([FromQuery] short? companyId, [FromQuery] short? branchId)
        {
            if(companyId.HasValue && companyId <= 0)
            {
                return BadRequest("Invalid Id.");
            }

            if (branchId.HasValue && branchId <= 0)
            {
                return BadRequest("Invalid Id.");
            }
            var branches = await _service.GetBranches(companyId, branchId);
            if (branches == null || !branches.Any())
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
        public async Task<IActionResult> Add([FromQuery] short companyId, [FromQuery] string branchName)
        {
            if (companyId <= 0 || String.IsNullOrEmpty(branchName))
            {
                return BadRequest("Invalid branch data.");
            }
            await _service.AddBranch(companyId, branchName, int.Parse(_user.UserId));
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromQuery] short branchId, [FromQuery] short companyId, [FromQuery] string branchName)
        {
            if (branchId <= 0 || companyId <= 0 || String.IsNullOrEmpty(branchName))
            {
                return BadRequest("Invalid branch data.");
            }
            await _service.UpdateBranch(branchId, companyId, branchName, int.Parse(_user.UserId));
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] short branchId)
        {
            if (branchId <= 0)
            {
                return BadRequest("Invalid branchId.");
            }
            await _service.DeleteBranch(branchId, int.Parse(_user.UserId));
            return NoContent();
        }
    }
}
