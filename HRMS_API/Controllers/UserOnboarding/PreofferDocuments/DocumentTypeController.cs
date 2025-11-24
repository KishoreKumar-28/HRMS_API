using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.Drawing;

namespace HRMS_API.Controllers.UserOnboarding.PreofferDocuments
{
    /// <summary>
    /// Controller for managing Document Type operations such as create, update, delete, and retrieval.
    /// </summary>
    [Authorize]
    [Route("api/document-type")]
    [ApiController]
    public class DocumentTypeController : ControllerBase
    {
        private readonly IDocumentTypeServices _documentTypeServices;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentTypeController"/> class.
        /// This constructor registers required services and utilities used by the controller to handle
        /// document type operations such as create, update, delete and retrieval.
        /// </summary>
        /// <param name="documentTypeServices">Service that provides document type related operations.</param>
        /// <param name="user">Accessor for the current user's context and permission checks.</param>
        /// <param name="options">Permission settings injected via <see cref="IOptions{PermissionSettings}"/>.</param>
        /// <param name="permissionValidator">Validator used to determine elevated permissions (e.g., super admin).</param>
        /// <param name="userManagementService">Service for user management operations used by the controller.</param>

        public DocumentTypeController(
            IDocumentTypeServices documentTypeServices,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options,
            IUserPermissionValidator permissionValidator,
            IUserManagementService userManagementService)
        {
            _documentTypeServices = documentTypeServices;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }

        #region Create Document Type

        /// <summary>
        /// Creates a new Document Type.
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync([FromBody] DocumentTypeCreateDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");
            if (dto == null) return BadRequest("Invalid document type data.");

            // Only Super Admin and HR Manager can create
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
            {
                return await CreateDocumentTypsAsync(dto, ct);
            }
            else if(await _user.HasPermissionAsync(userId, _options.Onboarding.DocumentsManage, ct))
            {
                return await CreateDocumentTypsAsync(dto,  ct);
            }

            throw new ForbiddenException("You do not have permission to create document types.");

            
        }

        private async Task<IActionResult> CreateDocumentTypsAsync(DocumentTypeCreateDto dto, CancellationToken ct)
        {
            var result = await _documentTypeServices.CreateDocumentTypeAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "Document type created successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to create document type.");
        }

        #endregion

        #region Update Document Type

        /// <summary>
        /// Updates an existing Document Type.
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateAsync([FromBody] DocumentTypeUpdateDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");
            if (dto == null) return BadRequest("Invalid update request payload.");

            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
            {
                return await UpdateDocumentTypsAsync(dto, ct);
            }
            else if (await _user.HasPermissionAsync(userId, _options.Onboarding.DocumentsManage, ct))
            {
                return await UpdateDocumentTypsAsync(dto, ct);
            }

            throw new ForbiddenException("You do not have permission to update document types.");

        }
        private async Task<IActionResult> UpdateDocumentTypsAsync(DocumentTypeUpdateDto dto, CancellationToken ct)
        {
            var result = await _documentTypeServices.UpdateDocumentTypeAsync(dto, ct);
            return result
                ? Ok("Document type updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to update document type.");
        }
        #endregion

        #region Delete Document Type

        /// <summary>
        /// Deactivates an existing Document Type instead of hard delete.
        /// </summary>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteAsync(int id, [FromQuery] string reason, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");

            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
            {
                return await DeleteDocumentTypsAsync(id,userId,reason, ct);
            }
            else if (await _user.HasPermissionAsync(userId, _options.Onboarding.DocumentsManage, ct))
            {
                return await DeleteDocumentTypsAsync(id, userId, reason, ct);
            }

            throw new ForbiddenException("You do not have permission to create document types.");

        }
        private async Task<IActionResult> DeleteDocumentTypsAsync(int id, int deletedBy, string reasonText, CancellationToken ct)
        {
            var result = await _documentTypeServices.DeleteDocumentTypeAsync(id, deletedBy, reasonText, ct);
            return result
                ? Ok("Document type deactivated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to deactivate document type.");
        }
        #endregion

        #region Get Document Type List

        /// <summary>
        /// Retrieves a paginated list of document types.
        /// Visible to all roles for dropdown binding and onboarding use.
        /// </summary>
        [HttpGet("get-document-type-list-pagination")]
        public async Task<IActionResult> GetListAsync(
            CancellationToken ct,
            string? searchText = null,
            string? type = null,
            int? documentTypeMasterId= null,
            bool? isActive = true,
            int? pageNo = 1,
            int? pageSize = 10,
            string? sortOrder = "asc")
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            // All roles can view
            var result = await _documentTypeServices.GetDocumentTypeListPagedAsync(
                searchText,type, documentTypeMasterId,isActive, pageNo, pageSize, sortOrder, ct);

            if (result == null || !result.Items.Any())
                return NotFound("No document types found.");

            return Ok(result);
        }


        [HttpGet("get-document-type-list")]
        public async Task<IActionResult> GetDocTypeListAsync(
            CancellationToken ct,
            string? searchText = null,
            string? type = null,
            int? documentTypeMasterId = null,
            bool? isActive = true,
            int? pageNo = 1,
            int? pageSize = 10,
            string? sortOrder = "asc")
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");

            // All roles can view
            var result = await _documentTypeServices.GetDocumentTypeListAsync(
                searchText, type, documentTypeMasterId, isActive,sortOrder, ct);

            return Ok(result);
        }

        #endregion


    }
}
