using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Application.Services.UserOnboarding;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System;
using System.Drawing;

namespace HRMS_API.Controllers.UserOnboarding.PostofferDocuments
{
    /// <summary>
    /// Controller for managing post-offer employee documents.
    /// </summary>
    [Authorize]
    [Route("api/postoffer-employee-document")]
    [ApiController]
    public class PostofferEmployeeDocumentController : ControllerBase
    {
        private readonly IPostofferEmployeeDocumentService _postofferEmployeeDocumentService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the <see cref="PostofferEmployeeDocumentController"/> class.
        /// </summary>
        /// <param name="postofferEmployeeDocumentService">The post-offer employee document service.</param>
        /// <param name="user">The current user accessor.</param>
        /// <param name="options">The permission settings options.</param>
        /// <param name="permissionValidator">The user permission validator.</param>
        /// <param name="userManagementService">The user management service.</param>

        public PostofferEmployeeDocumentController(
           IPostofferEmployeeDocumentService postofferEmployeeDocumentService,
           CurrentUserAccessor user,
           IOptions<PermissionSettings> options,
           IUserPermissionValidator permissionValidator,
           IUserManagementService userManagementService)
        {
            _postofferEmployeeDocumentService = postofferEmployeeDocumentService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }
        /// <summary>
        /// Creates a new post-offer employee document.
        /// </summary>
        /// <param name="dto">The data transfer object containing post-offer employee document details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>

        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync([FromBody] List<PostofferEmployeeDocumentCreateDto> dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null || dto.Count == 0)
                return BadRequest("No employee documents provided.");
            int dtoUserId = dto[0].UserId;
            var loggedCompanyId = _user.CompanyId();
            // Permission check
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
                return await CreateEmployeeDocumentAsync(dto, ct);

            // HR Permission (DocumentsManage)
            if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dtoUserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dtoUserId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only configure your own company post-offer employee documents.");
                return await CreateEmployeeDocumentAsync(dto, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsOwn, ct))
            {
                if (dtoUserId != userId)
                    throw new ForbiddenException("You can only create your own post-offer employee documents.");
                return await CreateEmployeeDocumentAsync(dto, ct);
            }

            throw new ForbiddenException("You do not have permission to create post-offer employee documents.");
        }

        private async Task<IActionResult> CreateEmployeeDocumentAsync(
      List<PostofferEmployeeDocumentCreateDto> dtos,
      CancellationToken ct)
        {
            if (dtos == null || dtos.Count == 0)
                return BadRequest("No employee documents provided.");

            bool result = await _postofferEmployeeDocumentService.CreatePostofferEmployeeDocumentBulkAsync(dtos, ct);
            return result
               ? StatusCode(StatusCodes.Status201Created,
                "post-offer employee documents created successfully.")
               : StatusCode(StatusCodes.Status500InternalServerError, "Failed to create post-offer employee document.");

        }
        /// <summary>
        /// Updates an existing post-offer employee document.
        /// </summary>
        /// <param name="dto">The data transfer object containing updated post-offer employee document details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the update operation.</returns>

        [HttpPut("update")]
        public async Task<IActionResult> UpdateAsync([FromBody] List<PostofferEmployeeDocumentUpdateDto> dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null || dto.Count == 0)
                return BadRequest("No employee documents provided.");
            int dtoUserId = dto[0].UserId;
            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
                return await UpdateEmployeeDocumentAsync(dto, ct);

            if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dtoUserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dtoUserId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update and configure post-offer documents for your assigned company.");
                return await UpdateEmployeeDocumentAsync(dto, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsOwn, ct))
            {
                if (dtoUserId != userId)
                    throw new ForbiddenException("You can only update your own post-offer employee documents.");
                return await UpdateEmployeeDocumentAsync(dto, ct);

            }

            throw new ForbiddenException("You do not have permission to update post-offer Company Documents.");
        }


        private async Task<IActionResult> UpdateEmployeeDocumentAsync(List<PostofferEmployeeDocumentUpdateDto> dtos, CancellationToken ct)
        {
            if (dtos == null || dtos.Count == 0)
                return BadRequest("No employee documents provided.");

            bool result = await _postofferEmployeeDocumentService.UpadatePostofferEmployeeDocumentBulkAsync(dtos, ct);
            return result
              ? Ok("post-offer employee document updated successfully.")
              : StatusCode(StatusCodes.Status500InternalServerError, "Failed to create post-offer employee document.");
        }

        /// <summary>
        /// Deactivates a post-offer employee document by its identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the post-offer employee document to deactivate.</param>
        /// <param name="reason">The reason for deactivation.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the deactivation operation.</returns>

        [HttpDelete("deactivate/{id}")]
        public async Task<IActionResult> DeactivateAsync(long id, [FromQuery] string reason, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
                return await DeactivateEmployeeDocumentAsync(id, reason, ct);
            var dto = await _postofferEmployeeDocumentService.GetPostofferEmployeeDocumentByIdAsync(id, ct);
            if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update and configure post-offer documents for your assigned company.");
                return await DeactivateEmployeeDocumentAsync(id, reason, ct);
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsOwn, ct))
            {
                if (dto.UserId != userId)
                    throw new ForbiddenException("You can only update your own post-offer employee documents.");
                return await DeactivateEmployeeDocumentAsync(id, reason, ct);

            }

            throw new ForbiddenException("You do not have permission to deactivate post-offer employee documents.");
        }
        private async Task<IActionResult> DeactivateEmployeeDocumentAsync(long id, string reason, CancellationToken ct)
        {
            var result = await _postofferEmployeeDocumentService.DeactivatePostofferEmployeeDocumentAsync(id, reason, ct);
            return result
                ? Ok("Post-offer employee document deactivated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to deactivate post-offer employee document.");
        }
        /// <summary>
        /// Retrieves all post-offer employee documents for a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user whose post-offer documents are to be retrieved.</param>
        /// <param name="type">The type of documents to filter by (optional).</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of post-offer employee documents for the specified user.</returns>

        [HttpGet("get-by-user/{userId:int}/{type?}")]
        public async Task<IActionResult> GetByEmployeeAsync(int userId, string? type, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(loggedUserId, ct);
            if (isSuperAdmin)
                return await GetByEmployeeAsyncInternal(userId, type, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct) ||
                await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsView, ct))
            {
                var targetUser = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view post-offer documents for your assigned company.");
                return await GetByEmployeeAsyncInternal(userId, type, ct);
            }
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsOwn, ct) ||
                await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsView, ct))
            {
                if (userId != loggedUserId)
                    throw new ForbiddenException("You can only view your own post-offer employee documents.");
                return await GetByEmployeeAsyncInternal(loggedUserId, type, ct);

            }
            throw new ForbiddenException("You do not have permission to view post-offer documents.");
        }
        private async Task<IActionResult> GetByEmployeeAsyncInternal(int userId, string? type, CancellationToken ct)
        {
            var result = await _postofferEmployeeDocumentService.GetPostofferEmployeeDocumentsWithMasterAsync(userId, type, ct);
            //if (result == null || !result.Any())
            //    return NotFound("No post-offer company documents found for this company.");
            return Ok(result);
        }
        /// <summary>
        /// Retrieves a post-offer employee document by its unique document identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the post-offer employee document.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> containing the post-offer employee document details.</returns>

        [HttpGet("get-by-document-id/{id:int}")]
        public async Task<IActionResult> GetByDocumentIdAsync(int id, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(loggedUserId, ct);
            if (isSuperAdmin)
                return await GetPostofferEmployeeDocumentByIdInternal(id, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct) ||
                await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsView, ct))
            {
                var dto = await _postofferEmployeeDocumentService.GetPostofferEmployeeDocumentByIdAsync(id, ct);
                var targetUser = await _userManagementService.GetUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {loggedUserId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view post-offer documents for your assigned company.");
                return await GetPostofferEmployeeDocumentByIdInternal(id, ct);
            }
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsOwn, ct) ||
                await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsView, ct))
            {
                var dto = await _postofferEmployeeDocumentService.GetPostofferEmployeeDocumentByIdAsync(id, ct);
                if (dto.UserId != loggedUserId)
                    throw new ForbiddenException("You can only view your own post-offer employee documents.");
                return await GetPostofferEmployeeDocumentByIdInternal(id, ct);

            }
            throw new ForbiddenException("You do not have permission to view post-offer documents.");
        }

        private async Task<IActionResult> GetPostofferEmployeeDocumentByIdInternal(long id, CancellationToken ct)
        {
            var result = await _postofferEmployeeDocumentService.GetPostofferEmployeeDocumentByIdAsync(id, ct);
            //if (result == null)
            //    return NotFound("post-offer employee document not found.");
            return Ok(result);
        }

    }
}
