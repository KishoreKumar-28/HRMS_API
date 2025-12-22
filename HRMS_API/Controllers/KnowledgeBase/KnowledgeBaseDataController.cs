using HRMS_Application.Interfaces.KnowledgeBase;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.KnowledgeBase;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;


namespace HRMS_API.Controllers.KnowledgeBase
{
    /// <summary>
    /// Controller for managing knowledge base data records.
    /// </summary>
    [Authorize]
    [Route("api/knowledge-base-data")]
    [ApiController]
    public class KnowledgeBaseDataController(
        IKnowledgeBaseDataService knowledgeBaseDataService,
        CurrentUserAccessor user,
       IOptions<PermissionSettings> options,
        IUserPermissionValidator permissionValidator,
        IUserManagementService userManagementService)
        : ControllerBase
    {
        private readonly IKnowledgeBaseDataService _knowledgeBaseDataService = knowledgeBaseDataService;
        private readonly CurrentUserAccessor _user = user;
        private readonly PermissionSettings _options = options.Value;
        private readonly IUserPermissionValidator _permissionValidator = permissionValidator;
        private readonly IUserManagementService _userManagementService = userManagementService;
        /// <summary>
        /// Creates knowledge base data records.
        /// </summary>
        /// <param name="dto">List of knowledge base data to be created</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Success status</returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync(
            [FromBody] List<KnowledgeBaseDataCreateDto> dto,
            CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null || !dto.Any())
                return BadRequest("Knowledge base data cannot be empty.");
            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
            {
                await _knowledgeBaseDataService.CreateAsync(dto, ct);
                return Ok(new { message = "Knowledge base data created successfully." });
            }
            throw new ForbiddenException("You do not have permission to create knowledge base data record.");
        }

        /// <summary>
        /// Updates existing knowledge base data records.
        /// </summary>
        /// <param name="dto">List of knowledge base data to be updated</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Success status</returns>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateAsync(
            [FromBody] List<KnowledgeBaseDataUpdateDto> dto,
            CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null || !dto.Any())
                return BadRequest("Knowledge base data cannot be empty.");
            if (await _user.HasPermissionAsync(userId, _options.UserManagement.ManageHr, ct))
            {
                await _knowledgeBaseDataService.UpdateAsync(dto, ct);
                return Ok(new { message = "Knowledge base data updated successfully." });
            }
            throw new ForbiddenException("You do not have permission to update knowledge base data record.");
        }

        /// <summary>
        /// Retrieves all knowledge base data with optional filters.
        /// </summary>
        /// <param name="companyId">Optional company Id filter</param>
        /// <param name="isActive">Optional active status filter</param>
        /// <param name="sortOrder">Sort order (asc/desc)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of knowledge base data</returns>
        [HttpGet("all-company")]
        public async Task<IActionResult> GetAllAsync(
            [FromQuery] Guid? companyId,
            [FromQuery] bool? isActive,
            [FromQuery] string? sortOrder,
            CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
            {
                var result = await _knowledgeBaseDataService
                .GetAllKnowledgeBaseDataAsync(companyId, isActive, sortOrder, ct);
                return Ok(result);
            }
            throw new ForbiddenException("You do not have permission to view knowledge base data record.");
        }
        /// <summary>
        /// Retrieves all knowledge base data with optional filters.
        /// </summary>  
        /// <param name="isActive">Optional active status filter</param>
        /// <param name="sortOrder">Sort order (asc/desc)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>List of knowledge base data</returns>
        [HttpGet("all")]
        public async Task<IActionResult> GetCompanyAsync(
            [FromQuery] bool? isActive,
            [FromQuery] string? sortOrder,
            CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            var companyId = _user.CompanyId();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            
                var result = await _knowledgeBaseDataService
                .GetAllKnowledgeBaseDataAsync(companyId, isActive, sortOrder, ct);
                return Ok(result);
           
        }
    }
}
