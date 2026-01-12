using HRMS_Application.Interfaces.ICompanyService;
using HRMS_Application.Services.CompanyService;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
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
    /// <summary>
    /// Controller for managing company-related operations such as retrieval, addition, update, and deletion.
    /// </summary>
    [Route("api/company")]
    [Authorize]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyController"/> class.
        /// </summary>
        /// <param name="service">Service for company operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings options.</param>
        public CompanyController(ICompanyService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        /// <summary>
        /// Retrieves a paged list of companies or a specific company by ID.
        /// </summary>
        /// <param name="id">Optional company ID to filter by.</param>
        /// <param name="pageNo">Page number for pagination.</param>
        /// <param name="pageSize">Page size for pagination.</param>
        /// <returns>Paged result of companies.</returns>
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

        /// <summary>
        /// Retrieves details of multiple companies along with their associated branches.
        /// </summary>
        /// <param name="companyIds">A list of company IDs for which company and branch details are to be retrieved.</param>
        /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
        /// <returns>
        /// Returns a list of companies including their branch details.
        /// </returns>
        /// <response code="200">Returns the list of companies with their branches.</response>
        /// <response code="400">If the company ID list is null or empty.</response>
        /// <response code="404">If no companies are found for the given IDs.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpPost("companies/with-branches")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetCompaniesWithBranchesAsync([FromBody] List<Guid> companyIds, CancellationToken cancellationToken)
        {
            if (companyIds == null || !companyIds.Any())
                return BadRequest("At least one company ID is required.");

            var result = await _service.GetCompaniesByIdsAsync(companyIds, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Adds a new company.
        /// </summary>
        /// <param name="companyName">Name of the company to add.</param>
        /// <returns>Status of the add operation.</returns>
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

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage))
            {
                AppLogger.Warn($"User {userId} attempted to add a company without permission.");
                return Forbid("You do not have permission to manage company master data.");
            }

            await _service.AddCompany(companyName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Updates an existing company.
        /// </summary>
        /// <param name="companyId">ID of the company to update.</param>
        /// <param name="companyName">New name for the company.</param>
        /// <returns>Status of the update operation.</returns>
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

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage))
            {
                AppLogger.Warn($"User {userId} attempted to add a company without permission.");
                return Forbid("You do not have permission to manage company master data.");
            }
            await _service.UpdateCompany(companyId, companyName, userId);
            return Ok();
        }

        /// <summary>
        /// Deletes a company by ID.
        /// </summary>
        /// <param name="companyId">ID of the company to delete.</param>
        /// <returns>Status of the delete operation.</returns>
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
            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage))
            {
                AppLogger.Warn($"User {userId} attempted to delete a company without permission.");
                return Forbid("You do not have permission to manage company master data.");
            }

            await _service.DeleteCompany(companyId, _user.UserIdInt());
            return NoContent();
        }
    }
}
