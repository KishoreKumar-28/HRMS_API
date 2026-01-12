using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Application.Services.UserOnboarding;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.Drawing;

namespace HRMS_API.Controllers.UserOnboarding.PreofferDocuments
{
    /// <summary>
    /// Controller for managing pre-offer employee documents.
    /// </summary>
    [Authorize]
    [Route("api/preoffer-employee-document")]
    [ApiController]
    public class PreofferEmployeeDocumentController : ControllerBase
    {
        private readonly IPreofferEmployeeDocumentService _preofferEmployeeDocumentService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;
        /// <summary>
        /// Initializes a new instance of the <see cref="PreofferEmployeeDocumentController"/> class.
        /// </summary>
        /// <param name="preofferEmployeeDocumentService">The pre-offer employee document service.</param>
        /// <param name="user">The current user accessor.</param>
        /// <param name="options">The permission settings options.</param>
        /// <param name="permissionValidator">The user permission validator.</param>
        /// <param name="userManagementService">The user management service.</param>

        public PreofferEmployeeDocumentController(
           IPreofferEmployeeDocumentService preofferEmployeeDocumentService,
           CurrentUserAccessor user,
           IOptions<PermissionSettings> options,
           IUserPermissionValidator permissionValidator,
           IUserManagementService userManagementService)
        {
            _preofferEmployeeDocumentService = preofferEmployeeDocumentService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }
        /// <summary>
        /// Creates a new pre-offer employee document.
        /// </summary>
        /// <param name="dto">The data transfer object containing pre-offer employee document details.</param>
        /// <param name="IsUser">The data to identify the User and Temp User</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>

        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync([FromBody] List<PreofferEmployeeDocumentCreateDto> dto,bool IsUser=false, CancellationToken ct=default)
        {
            
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null || dto.Count == 0)
                return BadRequest("No employee documents provided.");
            int dtoUserId = dto[0].UserId;
            if (IsUser)
            {
                var user = await _userManagementService.GetUserByIdAsync(dtoUserId,ct);
                if (user == null)
                    return BadRequest("User not found");
                dtoUserId = (int)user.TempUserId;
                foreach (var item in dto) 
                {
                    item.UserId = dtoUserId;
                }
            }

            var loggedCompanyId = _user.CompanyId();
            // Permission check
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
                return await CreateEmployeeDocumentAsync(dto, ct);

            // HR Permission (DocumentsManage)
            if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                var targetUser = await _userManagementService.GetTempUserByIdAsync(dtoUserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dtoUserId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only configure your own company pre-offer employee documents.");
                return await CreateEmployeeDocumentAsync(dto, ct);
            }
            else if (string.Equals(_user.EmpType, UserOnboardingConstants.TempUser, StringComparison.Ordinal) && (!IsUser))
            {
                if (dtoUserId != userId)
                    throw new ForbiddenException("You can only create your own pre-offer employee documents.");
                return await CreateEmployeeDocumentAsync(dto, ct);
            }
            else if (IsUser)
            {
                return await CreateEmployeeDocumentAsync(dto, ct);
            }

            throw new ForbiddenException("You do not have permission to create Pre-offer employee documents.");
        }

        private async Task<IActionResult> CreateEmployeeDocumentAsync(
      List<PreofferEmployeeDocumentCreateDto> dtos,
      CancellationToken ct)
        {
            if (dtos == null || dtos.Count == 0)
                return BadRequest("No employee documents provided.");

            bool result = await _preofferEmployeeDocumentService.CreatePreofferEmployeeDocumentBulkAsync(dtos, ct);
            return result
               ? StatusCode(StatusCodes.Status201Created,
                "Pre-offer employee documents created successfully.")
               : StatusCode(StatusCodes.Status500InternalServerError, "Failed to create Pre-offer employee document.");
           
        }
        /// <summary>
        /// Updates an existing pre-offer employee document.
        /// </summary>
        /// <param name="dto">The data transfer object containing updated pre-offer employee document details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the update operation.</returns>

        [HttpPut("update")]
        public async Task<IActionResult> UpdateAsync([FromBody]List<PreofferEmployeeDocumentUpdateDto> dto, bool IsUser = false, CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null || dto.Count == 0)
                return BadRequest("No employee documents provided.");
            int dtoUserId = dto[0].UserId;

            if (IsUser)
            {
                var user = await _userManagementService.GetUserByIdAsync(dtoUserId, ct);
                if (user == null)
                    return BadRequest("User not found");
                dtoUserId = (int)user.TempUserId;
                foreach (var item in dto)
                {
                    item.UserId = dtoUserId;
                }
            }
            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
                return await UpdateEmployeeDocumentAsync(dto, ct);

            if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                var targetUser = await _userManagementService.GetTempUserByIdAsync(dtoUserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dtoUserId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update and configure Pre-offer documents for your assigned company.");
                return await UpdateEmployeeDocumentAsync(dto, ct);
            }
            else if (string.Equals(_user.EmpType, UserOnboardingConstants.TempUser, StringComparison.Ordinal) && (!IsUser))
            {
                if (dtoUserId != userId)
                    throw new ForbiddenException("You can only update your own pre-offer employee documents.");
                return await UpdateEmployeeDocumentAsync(dto, ct);

            }
            else if (IsUser)
            {
                return await UpdateEmployeeDocumentAsync(dto, ct);
            }
            
            throw new ForbiddenException("You do not have permission to update Pre-offer Company Documents.");
        }


        private async Task<IActionResult> UpdateEmployeeDocumentAsync(List<PreofferEmployeeDocumentUpdateDto> dtos, CancellationToken ct)
        {
            if (dtos == null || dtos.Count == 0)
                return BadRequest("No employee documents provided.");
           
            bool result = await _preofferEmployeeDocumentService.UpadatePreofferEmployeeDocumentBulkAsync(dtos, ct);
            return result
              ? Ok("Pre-offer employee document updated successfully.")
              : StatusCode(StatusCodes.Status500InternalServerError, "Failed to create Pre-offer employee document.");
        }

        /// <summary>
        /// Deactivates a pre-offer employee document by its identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the pre-offer employee document to deactivate.</param>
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
            var dto = await _preofferEmployeeDocumentService.GetPreofferEmployeeDocumentByIdAsync(id, ct);
            if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsManage, ct))
            { 
                var targetUser = await _userManagementService.GetTempUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {dto.UserId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only update and configure Pre-offer documents for your assigned company.");
                return await DeactivateEmployeeDocumentAsync(id, reason, ct);
            }
            else if (string.Equals(_user.EmpType, UserOnboardingConstants.TempUser, StringComparison.Ordinal))
            {
                if (dto.UserId != userId)
                    throw new ForbiddenException("You can only update your own pre-offer employee documents.");
                return await DeactivateEmployeeDocumentAsync(id, reason, ct);

            }

            throw new ForbiddenException("You do not have permission to deactivate Pre-offer employee documents.");
        }
        private async Task<IActionResult> DeactivateEmployeeDocumentAsync(long id, string reason, CancellationToken ct)
        {
            var result = await _preofferEmployeeDocumentService.DeactivatePreofferEmployeeDocumentAsync(id, reason, ct);
            return result
                ? Ok("Pre-offer employee document deactivated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to deactivate Pre-offer employee document.");
        }
        /// <summary>
        /// Retrieves all pre-offer employee documents for a specific user.
        /// </summary>
        /// <param name="userId">The unique identifier of the user whose pre-offer documents are to be retrieved.</param>
        /// <param name="type">The type of documents to filter by (optional).</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> containing the list of pre-offer employee documents for the specified user.</returns>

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
                var targetUser = await _userManagementService.GetTempUserByIdAsync(userId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view Pre-offer documents for your assigned company.");
                return await GetByEmployeeAsyncInternal(userId,type, ct);
            }
            else if (string.Equals(_user.EmpType, UserOnboardingConstants.TempUser, StringComparison.Ordinal))
            {
                if (userId != loggedUserId)
                    throw new ForbiddenException("You can only update your own pre-offer employee documents.");
                return await GetByEmployeeAsyncInternal(loggedUserId,type, ct);

            }
            throw new ForbiddenException("You do not have permission to view Pre-offer documents.");
        }
        private async Task<IActionResult> GetByEmployeeAsyncInternal(int userId,string? type,  CancellationToken ct)
        {
            var result = await _preofferEmployeeDocumentService.GetPreofferEmployeeDocumentsWithMasterAsync(userId, type, ct);
            //if (result == null || !result.Any())
            //    return NotFound("No Pre-offer company documents found for this company.");
            return Ok(result);
        }
        /// <summary>
        /// Retrieves a pre-offer employee document by its unique document identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the pre-offer employee document.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> containing the pre-offer employee document details.</returns>

        [HttpGet("get-by-document-id/{id:int}")]
        public async Task<IActionResult> GetByDocumentIdAsync(int id, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(loggedUserId, ct);
            if (isSuperAdmin)
                return await GetPreofferEmployeeDocumentByIdInternal(id, ct);
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct) ||
                await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsView, ct))
            {
                var dto = await _preofferEmployeeDocumentService.GetPreofferEmployeeDocumentByIdAsync(id, ct);
                var targetUser = await _userManagementService.GetTempUserByIdAsync(dto.UserId, ct);
                if (targetUser == null)
                    return NotFound($"User {loggedUserId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view Pre-offer documents for your assigned company.");
                return await GetPreofferEmployeeDocumentByIdInternal(id, ct);
            }
            else if (string.Equals(_user.EmpType, UserOnboardingConstants.TempUser, StringComparison.Ordinal))
            {
                var dto = await _preofferEmployeeDocumentService.GetPreofferEmployeeDocumentByIdAsync(id, ct);
                if (dto.UserId != loggedUserId)
                    throw new ForbiddenException("You can only update your own pre-offer employee documents.");
                return await GetPreofferEmployeeDocumentByIdInternal(id, ct);

            }
            throw new ForbiddenException("You do not have permission to view Pre-offer documents.");
        }

        private async Task<IActionResult> GetPreofferEmployeeDocumentByIdInternal(long id, CancellationToken ct)
        {
            var result = await _preofferEmployeeDocumentService.GetPreofferEmployeeDocumentByIdAsync(id, ct);
            //if (result == null)
            //    return NotFound("Pre-offer employee document not found.");
            return Ok(result);
        }


        [HttpGet("get-user/{userId:int}/{type?}")]
        public async Task<IActionResult> GetByEmployeeUserAsync(int userId, string? type, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(loggedUserId, ct);
            if (isSuperAdmin)
            {
                var userInfo = await _userManagementService.GetUserByIdAsync(userId, ct);
                if(userInfo==null)
                      return NotFound($"User {userId} not found.");

                return await GetByEmployeeAsyncInternal((int)userInfo.TempUserId, type, ct);
            }                
            else if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct) ||
                await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsView, ct))
            {
                var userInfo = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (userInfo == null)
                    return NotFound($"User {userId} not found.");
                var targetUser = await _userManagementService.GetTempUserByIdAsync((int)userInfo.TempUserId, ct);
                if (targetUser == null)
                    return NotFound($"User {userId} not found.");
                if (targetUser.CompanyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view Pre-offer documents for your assigned company.");
                return await GetByEmployeeAsyncInternal((int)userInfo.TempUserId, type, ct);
            }
            else if (string.Equals(_user.EmpType, UserOnboardingConstants.TempUser, StringComparison.Ordinal))
            {
                if (userId != loggedUserId)
                    throw new ForbiddenException("You can only update your own pre-offer employee documents.");
                var userInfo = await _userManagementService.GetUserByIdAsync(userId, ct);
                if (userInfo == null)
                    return NotFound($"User {userId} not found.");

                return await GetByEmployeeAsyncInternal((int)userInfo.TempUserId, type, ct);

            }
            throw new ForbiddenException("You do not have permission to view Pre-offer documents.");
        }
    }
}
