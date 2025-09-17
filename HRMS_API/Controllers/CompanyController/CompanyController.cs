using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Services.CompanyService;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Runtime.CompilerServices;

namespace HRMS_API.Controllers.CompanyController
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _service;
        private readonly CurrentUserAccessor _user;

        public CompanyController(ICompanyService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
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
            if (String.IsNullOrEmpty(companyName))
            {
                return BadRequest("Invalid company data.");
            }
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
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
            await _service.DeleteCompany(companyId, _user.UserIdInt());
            return NoContent();
        }
    }
}
