using HRMS_Application.Interfaces.CompanyBranchAddressService;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.CompanyBranchAddressController
{   
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class CompanyBranchAddressController : ControllerBase
    {
        private readonly ICompanyBranchAddressService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        public CompanyBranchAddressController(ICompanyBranchAddressService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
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

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters))
            {
                AppLogger.Warn($"User {userId} attempted to add a company without permission.");
                return Forbid("You do not have permission to manage company master data.");
            }

            var companyId = _user.CompanyId();
            if(companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }
            await _service.AddBranchAddress(dto, userId, companyId);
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
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters))
            {
                AppLogger.Warn($"User {userId} attempted to add a company without permission.");
                return Forbid("You do not have permission to manage company master data.");
            }

            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }

            await _service.UpdateBranchAddress(dto, userId, companyId);
            return Ok();
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] short? branchId, [FromQuery] short? branchAddressId, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            if (branchId.HasValue && branchId <= 0)
            {
                return BadRequest("Invalid Id.");
            }

            if (branchAddressId.HasValue && branchAddressId <= 0)
            {
                return BadRequest("Invalid Id.");
            }

            var branchAddress = await _service.GetBranchAddresses(branchId, branchAddressId, pageNo, pageSize);

            if(branchAddress == null)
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
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters))
            {
                AppLogger.Warn($"User {userId} attempted to add a company without permission.");
                return Forbid("You do not have permission to manage company master data.");
            }

            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
            {
                return BadRequest("companyId not found");
            }
            await _service.DeleteBranchAddress(branchAddressId, userId, companyId);
            return NoContent();
        }

    }
}
