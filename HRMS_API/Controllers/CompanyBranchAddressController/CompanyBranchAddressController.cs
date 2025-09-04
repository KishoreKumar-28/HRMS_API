using HRMS_Application.Interfaces.CompanyBranchAddressService;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.CompanyBranchAddressController
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyBranchAddressController : ControllerBase
    {
        private readonly ICompanyBranchAddressService _service;
        private readonly CurrentUserAccessor _user;
        public CompanyBranchAddressController(ICompanyBranchAddressService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromBody] BranchAddressDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Invalid branch address data.");
            }
            await _service.AddBranchAddress(dto, int.Parse(_user.UserId));
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromBody] BranchAddressDto dto)
        {
            if(dto == null)
            {
                return BadRequest("Invalid branch address data.");
            }

            await _service.UpdateBranchAddress(dto, int.Parse(_user.UserId));
            return Ok();
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] short? branchId, [FromQuery] short? branchAddressId)
        {
            if (branchId.HasValue && branchId <= 0)
            {
                return BadRequest("Invalid Id.");
            }

            if (branchAddressId.HasValue && branchAddressId <= 0)
            {
                return BadRequest("Invalid Id.");
            }

            var branchAddress = await _service.GetBranchAddresses(branchId);

            if(branchAddress == null || !branchAddress.Any())
            {
                return NotFound("No branch Address found.");
            }

            return Ok(branchAddress);
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromQuery] short branchAddressId)
        {
            if(branchAddressId <= 0)
            {
                return BadRequest("invalid branchAddressId");
            }
            await _service.DeleteBranchAddress(branchAddressId, int.Parse(_user.UserId));
            return NoContent();
        }

    }
}
