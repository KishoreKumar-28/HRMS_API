using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Services.CompanyService;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.Runtime.CompilerServices;

namespace HRMS_API.Controllers.CompanyController
{    
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        public CompanyController(ICompanyService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        [HttpGet]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]      
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] Guid? id, int pageNo = 1, int pageSize = 10)
        {
            var pagedCompanies = await _service.GetCompanies(id, pageNo, pageSize);

            if(pagedCompanies == null)
            {
                return NotFound("No company found.");
            }

            return Ok(pagedCompanies);            
        }

        [HttpPost]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)] 
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Add([FromQuery] string companyName)
        {
            AppLogger.Info($"Attempting to add company: {companyName}");

            if (String.IsNullOrEmpty(companyName))
            {
                AppLogger.Warn("Company name is null or empty.");
                return BadRequest("Invalid company data.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid user information in token.");
            }

            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters))
            {
                AppLogger.Warn($"User {userId} attempted to add a company without permission.");
                return Forbid("You do not have permission to manage company master data.");
            }

            await _service.AddCompany(companyName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromQuery]Guid companyId, [FromQuery] string companyName)
        {
            if (companyId == Guid.Empty)
            {
                return BadRequest("Invalid CompanyId");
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
            await _service.UpdateCompany(companyId, companyName, userId);
            return Ok();
        }

        [HttpDelete]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(Guid companyId)
        {
            if (companyId == Guid.Empty)
            {
                return BadRequest("Invalid CompanyId");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters))
            {
                AppLogger.Warn($"User {userId} attempted to delete a company without permission.");
                return Forbid("You do not have permission to manage company master data.");
            }

            await _service.DeleteCompany(companyId, _user.UserIdInt());
            return NoContent();
        }
    }
}
