using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using SendGrid.Helpers.Errors.Model;
using System;

namespace HRMS_API.Controllers.UserOnboarding.PreofferDocuments
{
    /// <summary>
    /// Controller for managing Document Type Master operations such as create, update, delete, and retrieval.
    /// </summary>
    [Authorize]
    [Route("api/document-type-master")]
    [ApiController]
    public class DocumentTypeMasterController : ControllerBase
    {
        private readonly IDocumentTypeMasterServices _documentTypeMasterServices;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentTypeMasterController"/> class.
        /// </summary>
        /// <param name="documentTypeMasterServices">Service for document type master operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        /// <param name="options">Permission settings options.</param>
        /// <param name="permissionValidator">Validator for user permissions.</param>
        /// <param name="userManagementService">Service for user management operations.</param>
        public DocumentTypeMasterController(
            IDocumentTypeMasterServices documentTypeMasterServices,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options,
            IUserPermissionValidator permissionValidator,
            IUserManagementService userManagementService)
        {
            _documentTypeMasterServices = documentTypeMasterServices;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }
       
        /// <summary>
        /// Creates a new Document Type Master record.
        /// </summary>
        /// <param name="dto">The data transfer object containing information for the new document type master.</param>
        /// <param name="ct">A cancellation token to cancel the operation.</param>
        /// <returns>
        /// Returns a 201 Created response if successful, 401 Unauthorized if user information is invalid,
        /// 400 Bad Request if the input data is invalid, or 500 Internal Server Error if creation fails.
        /// Throws ForbiddenException if the user is not a Super Admin.
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync([FromBody] DocumentTypeMasterCreateDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");
            if (dto == null) return BadRequest("Invalid document type data.");

            if (!await _permissionValidator.IsSuperAdmin(userId, ct))
                throw new ForbiddenException("Only Super Admins can create document type masters.");

            var result = await _documentTypeMasterServices.CreateDocumentTypeMasterAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "Document type master created successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to create document type master.");
        }
        /// <summary>
        /// Updates an existing Document Type Master record.
        /// </summary>
        /// <param name="dto">The data transfer object containing update information for the document type master.</param>
        /// <param name="ct">A cancellation token to cancel the operation.</param>
        /// <returns>
        /// Returns 200 OK if update succeeds, 400 Bad Request if the payload is invalid,
        /// 401 Unauthorized if user information is invalid, or 500 Internal Server Error if update fails.
        /// Throws ForbiddenException if the user is not a Super Admin.
        /// </returns>

        [HttpPut("update")]
        public async Task<IActionResult> UpdateAsync([FromBody] DocumentTypeMasterUpdateDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");
            if (dto == null) return BadRequest("Invalid update request payload.");

            if (!await _permissionValidator.IsSuperAdmin(userId, ct))
                throw new ForbiddenException("Only Super Admins can update document type masters.");

            var result = await _documentTypeMasterServices.UpdateDocumentTypeMasterAsync(dto, ct);
            return result
                ? Ok("Document type master updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to update document type master.");
        }
        /// <summary>
        /// Deletes an existing Document Type Master record.
        /// </summary>
        /// <param name="id">The unique identifier of the document type master to delete.</param>
        /// <param name="reason">The reason for deleting the document type master.</param>
        /// <param name="ct">A cancellation token to cancel the operation.</param>
        /// <returns>
        /// Returns 200 OK if deletion exceeds 401 Unauthorized if user information is invalid,
        /// or 500 Internal Server Error if deletion fails. Throws ForbiddenException if the user is not a Super Admin.
        /// </returns>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteAsync(int id, [FromQuery] string reason, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");

            if (!await _permissionValidator.IsSuperAdmin(userId, ct))
                throw new ForbiddenException("Only Super Admins can delete document type masters.");

            var result = await _documentTypeMasterServices.DeleteDocumentTypeMasterAsync(id, userId,reason, ct);
            return result
                ? Ok("Document type master deleted successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete document type master.");
        }

        /// <summary>
        /// Retrieves a paged list of Document Type Master entries.
        /// </summary>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <param name="searchText">Optional search text to filter document types.</param>
        /// <param name="type">Optional search text to filter document types.</param>
        /// <param name="isActive">Optional flag to filter by active status. Defaults to true.</param>
        /// <param name="pageNo">Optional page number (1-based). Defaults to 1.</param>
        /// <param name="pageSize">Optional page size. Defaults to 10.</param>
        /// <param name="sortOrder">Optional sort order ("asc" or "desc"). Defaults to "asc".</param>
        /// <returns>
        /// Returns 200 OK with the paged result when items are found,
        /// 401 Unauthorized when user information in token is invalid,
        /// or 404 NotFound when no document type masters are found.
        /// </returns>
        [HttpGet("get-document-type-list-pagination")]
        public async Task<IActionResult> GetListAsync(
            CancellationToken ct,
            string? searchText = null,
            string? type = null,
            bool? isActive = true,
            int? pageNo = 1,
            int? pageSize = 10, string? sortOrder = "asc")
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");

            // All roles can view
            var result = await _documentTypeMasterServices.GetDocumentTypeMasterListPagedAsync(searchText, type, isActive, pageNo, pageSize, sortOrder,ct);
            if (result == null || !result.Items.Any())
                return NotFound("No document type masters found.");

            return Ok(result);
        }
        /// <summary>
        /// Retrieves a list of document type master entries optionally filtered by search text and active flag.
        /// </summary>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <param name="searchText">Optional search text to filter document types.</param>
        /// <param name="type">Optional search text to filter document types.</param>
        /// <param name="isActive">Optional flag to filter by active status. Defaults to true.</param>
        /// <param name="sortOrder">Optional sort order ("asc" or "desc"). Defaults to "asc".</param>
        /// <returns>ActionResult containing the list of document type masters or Unauthorized if token is invalid.</returns>

        [HttpGet("get-document-type-list")]
        public async Task<IActionResult> GetDocumentTypeMasterAsync(
            CancellationToken ct,
            string? searchText = null,
            string? type = null,
            bool? isActive = true,
            string? sortOrder = "asc")
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");

            // All roles can view
            var result = await _documentTypeMasterServices.GetDocumentTypeMasterListAsync(searchText,type, isActive, sortOrder, ct);
          
            return Ok(result);
        }
        /// <summary>
        /// Retrieves a list of all document type master entries, optionally filtered by a specific ID.
        /// </summary>
        /// <param name="id">Optional unique identifier to filter the document type master list.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// Returns 200 OK with the list of document type masters, or 401 Unauthorized if user information in token is invalid.
        /// </returns>
        [HttpGet("get-document-type-list-all")]
        public async Task<IActionResult> GetDocumentTypeMasterListAllAsync(int? id = null,string? type=null, CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information in token.");
            
            // All roles can view
            var result = await _documentTypeMasterServices.GetDocumentTypeMasterListAllAsync(id, type,ct);

            return Ok(result);
        }

    }
}
