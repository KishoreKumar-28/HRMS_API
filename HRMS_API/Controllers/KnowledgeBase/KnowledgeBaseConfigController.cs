using HRMS_Application.Interfaces.KnowledgeBase;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.KnowledgeBase;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using PasswordProtectedChecker;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.KnowledgeBase
{
    [Authorize]
    [Route("api/knowledge-base-config")]
    [ApiController]
    public class KnowledgeBaseConfigController(
        IKnowledgeBaseConfigService knowledgeBaseConfigService,
        CurrentUserAccessor user,
       IOptions<PermissionSettings> options,
        IUserPermissionValidator permissionValidator,
        IUserManagementService userManagementService)
        : ControllerBase
    {
        private readonly IKnowledgeBaseConfigService _knowledgeBaseConfigService = knowledgeBaseConfigService;
        private readonly CurrentUserAccessor _user = user;
        private readonly PermissionSettings _options = options.Value;
        private readonly IUserPermissionValidator _permissionValidator = permissionValidator;
        private readonly IUserManagementService _userManagementService = userManagementService;

        /// <summary>
        /// Retrieves knowledge base configuration entries for the specified company,
        /// including hierarchy and related metadata.
        /// </summary>
        /// <param name="companyId">Company ID for filtering configuration records.</param>
        /// <param name="isActive">Filter by active/inactive status.</param>
        /// <param name="sortOrder">Sort order: 'asc' or 'desc' for module names.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// Returns a hierarchical list of <see cref="KnowledgeBaseConfigGridDto"/>.
        /// </returns>
        /// <response code="200">Successfully retrieved data.</response>
        /// <response code="500">Internal server error.</response>
        [HttpGet("all")]
        [ProducesResponseType(typeof(List<KnowledgeBaseConfigGridDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllKnowledgeBaseConfigAsync(
            [FromQuery] Guid? companyId,
            [FromQuery] bool? isActive,
            [FromQuery] string? sortOrder,
            CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
            {
                var result = await _knowledgeBaseConfigService.GetAllKnowledgeBaseConfigAsync(
                    companyId, isActive, sortOrder, ct);

                return Ok(result);
            }
            throw new ForbiddenException("You do not have permission to view knowledge base configuration record.");
        }

        /// <summary>
        /// Creates knowledge base configuration records for a company.
        /// Accepts multiple KBIds and creates configuration entries for each one.
        /// </summary>
        /// <param name="dto">The configuration creation request containing CompanyId and KBIds.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// Returns true when all configuration entries are successfully created.
        /// </returns>
        /// <response code="201">Configuration created successfully.</response>
        /// <response code="400">Invalid request data.</response>
        /// <response code="500">Internal server error.</response>
        [HttpPost("create")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateKnowledgeBaseConfigAsync(
            [FromBody] KnowledgeConfigCreateDto dto,
            CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
            {
                var result = await _knowledgeBaseConfigService.CreateAsync(dto, ct);

                return result
                     ? StatusCode(StatusCodes.Status201Created,
                         "Knowledge base master configuration successfully.")
                     : StatusCode(StatusCodes.Status500InternalServerError, "Failed to create knowledge base configuration record.");
            }
            throw new ForbiddenException("You do not have permission to create knowledge base configuration record.");
        }
    }
}
