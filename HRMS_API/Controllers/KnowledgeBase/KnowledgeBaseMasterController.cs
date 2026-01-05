using HRMS_Application.Interfaces.KnowledgeBase;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.KnowledgeBase
{
    /// <summary>
    /// Controller for managing Knowledge Base Master records.
    /// </summary>
    [Authorize]
    [Route("api/knowledge-base-master")]
    [ApiController]
    public class KnowledgeBaseMasterController(
        IKnowledgeBaseMasterService knowledgeBaseMasterService,
        CurrentUserAccessor user,
       IOptions<PermissionSettings> options,
        IUserPermissionValidator permissionValidator,
        IUserManagementService userManagementService)
        : ControllerBase
    {
        private readonly IKnowledgeBaseMasterService _knowledgeBaseMasterService = knowledgeBaseMasterService;
        private readonly CurrentUserAccessor _user = user;
        private readonly PermissionSettings _options = options.Value;
        private readonly IUserPermissionValidator _permissionValidator = permissionValidator;
        private readonly IUserManagementService _userManagementService = userManagementService;

        /// <summary>
        /// Creates a new knowledge base master record.
        /// </summary>
        /// <param name="dto">The knowledge base master details to create.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// Returns 201 Created if successful, 401 Unauthorized if user information is invalid,
        /// 400 Bad Request if input is invalid, or 500 Internal Server Error if creation fails.
        /// Throws ForbiddenException if the user does not have permission.
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync([FromBody] KnowledgeBaseMasterCreateDto dto, CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null)
                return BadRequest("No knowledge base master details provided.");
            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
            {
               
                var result = await _knowledgeBaseMasterService.CreateKnowledgeBaseMasterAsync(dto, companyId, ct);
                return result
                    ? StatusCode(StatusCodes.Status201Created,
                        "Knowledge base master created successfully.")
                    : StatusCode(StatusCodes.Status500InternalServerError, "Failed to create knowledge base master record.");
            }
            throw new ForbiddenException("You do not have permission to create knowledge base master record.");
        }
        /// <summary>
        /// Updates an existing knowledge base master record.
        /// </summary>
        /// <param name="dto">The knowledge base master details to update.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// Returns 200 OK if successful, 401 Unauthorized if user information is invalid,
        /// 400 Bad Request if input is invalid, or 500 Internal Server Error if update fails.
        /// Throws ForbiddenException if the user does not have permission.
        /// </returns>
        [HttpPost("update")]
        public async Task<IActionResult> UpdateAsync([FromBody] KnowledgeBaseMasterUpdateDto dto, CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null)
                return BadRequest("No knowledge base master details provided.");
         
            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
            { 
                var result = await _knowledgeBaseMasterService.UpdateKnowledgeBaseMasterAsync(dto, companyId, ct);
                return result
                    ? StatusCode(StatusCodes.Status200OK,
                        "Knowledge base master updated successfully.")
                    : StatusCode(StatusCodes.Status500InternalServerError, "Failed to update knowledge base master record.");
            }
            throw new ForbiddenException("You do not have permission to update knowledge base master record.");
        }
        /// <summary>
        /// Retrieves a hierarchical list of knowledge base master records,
        /// including child nodes based on the provided filters.
        /// </summary>
        /// <param name="searchText">Search keyword to filter by module name.</param>
        /// <param name="parentId">Optional parent ID to filter and load child records.</param>
        /// <param name="isActive">Filter by active or inactive records.</param>
        /// <param name="sortOrder">Sort order: 'asc' or 'desc'. Default is 'asc'.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>
        /// Returns a list of <see cref="KnowledgeBaseMasterGridDto"/> objects,
        /// each containing hierarchical child knowledge base entries.
        /// </returns>
        /// <response code="200">Returns the filtered list of knowledge base items.</response>
        /// <response code="500">If an internal server error occurs.</response>
        [HttpGet("all")]
        [ProducesResponseType(typeof(List<KnowledgeBaseMasterGridDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllKnowledgeBaseMastersAsync(
            [FromQuery] string? searchText,
            [FromQuery] int? parentId,
            [FromQuery] bool? isActive,
            [FromQuery] string? sortOrder,
            CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
            {
                var result = await _knowledgeBaseMasterService.GetAllKnowledgeBaseMastersAsync(companyId,
                    searchText,
                    parentId,
                    isActive,
                    sortOrder,
                    ct);

                return Ok(result);
            }
            throw new ForbiddenException("You do not have permission to view knowledge base master record.");
        }

        /// <summary>
        /// Retrieves a knowledge base master record by its unique identifier.
        /// </summary>
        /// <param name="kbId">The unique ID of the knowledge base master record.</param>
        /// <param name="ct">Cancellation token for the request.</param>
        /// <returns>
        /// Returns a <see cref="KnowledgeBaseMasterDto"/> object containing the details
        /// of the requested knowledge base entry.
        /// </returns>
        /// <response code="200">Returns the requested knowledge base master entry.</response>
        /// <response code="404">If the knowledge base ID is not found.</response>
        /// <response code="500">If an unexpected error occurs.</response>
        [HttpGet("{kbId:int}")]
        [ProducesResponseType(typeof(KnowledgeBaseMasterDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetKnowledgeBaseMasterByIdAsync(int kbId, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
            {
                var dto = await _knowledgeBaseMasterService.GetKnowledgeBaseMasterByIdAsync(kbId, companyId, ct);
                return Ok(dto);
            }
            throw new ForbiddenException("You do not have permission to view knowledge base master record.");
        }

    }
}
