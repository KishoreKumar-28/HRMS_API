using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Services.CompanyService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace HRMS_API.Controllers.CompanyController
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _service;

        public CompanyController(ICompanyService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]      
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Get([FromQuery] short? id)
        {
            if (id.HasValue && id <= 0)
            {
                return BadRequest("Invalid Id.");
            }

            var companies = await _service.GetCompanies(id);

            if (companies == null || !companies.Any())
            {
                return NotFound("No company found.");
            }

            return Ok(companies);
        }

        [HttpPost]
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

            await _service.AddCompany(companyName);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromQuery]short companyId, [FromQuery] string companyName)
        {
            if (companyId <= 0)
            {
                return BadRequest("Invalid CompanyId");
            }

            await _service.UpdateCompany(companyId, companyName);
            return Ok();
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(short companyId)
        {
            if (companyId <= 0)
            {
                return BadRequest("Invalid CompanyId");
            }
            await _service.DeleteCompany(companyId);
            return NoContent();
        }
    }
}
