using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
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
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers.UserOnboarding.PreofferDocuments
{
    /// <summary>
    /// Controller for managing Pre-offer Company Document operations such as create, update, deactivate, and retrieval.
    /// </summary>
    [Authorize]
    [Route("api/preoffer-company-document")]
    [ApiController]
    public class PreofferCompanyDocumentController : ControllerBase
    {
        private readonly IPreofferCompanyDocumentService _preofferCompanyDocumentService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="PreofferCompanyDocumentController"/> class.
        /// This controller handles all Pre-offer document configuration for each company.
        /// </summary>
        public PreofferCompanyDocumentController(
            IPreofferCompanyDocumentService preofferCompanyDocumentService,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options,
            IUserPermissionValidator permissionValidator,
            IUserManagementService userManagementService)
        {
            _preofferCompanyDocumentService = preofferCompanyDocumentService;
            _user = user;
            _options = options.Value;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
        }

        #region Create Preoffer Company Document

        /// <summary>
        /// Creates a new Pre-offer Company Document mapping for a given company.
        /// Allowed for Super Admins and HR roles only.
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> CreateAsync([FromBody] PreOffComDocCreateDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null)
                return BadRequest("Invalid Pre-offer company document data.");
            var loggedCompanyId = _user.CompanyId();
            // Permission check
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
                return await CreateDocumentAsync(dto, ct);

            // HR Permission (DocumentsManage)
            //if (await _user.HasPermissionAsync(userId, _options.Onboarding.DocumentsManage, ct))
            //{
            //    if (dto.CompanyId != loggedCompanyId)
            //        throw new ForbiddenException("You can only configure your own company pre-offer documents.");
            //    return await CreateDocumentAsync(dto, ct);
            //}


            throw new ForbiddenException("You do not have permission to create Pre-offer company documents.");
        }

        private async Task<IActionResult> CreateDocumentAsync(PreOffComDocCreateDto dto, CancellationToken ct)
        {
            foreach (var docId in dto.Ids)
            {
                PreofferCompanyDocumentCreateDto newDto=new PreofferCompanyDocumentCreateDto();
                newDto.CompanyId = dto.CompanyId;
                newDto.DocumentTypeId = docId.DocumentTypeId;
                newDto.IsRequired = docId.IsRequired;
                var result = await _preofferCompanyDocumentService.CreatePreofferCompanyDocumentAsync(newDto, ct);
            }
            return StatusCode(StatusCodes.Status201Created, "Pre-offer company document created successfully.");
        }

        #endregion

        #region Update Preoffer Company Document

        /// <summary>
        /// Updates an existing Pre-offer Company Document mapping.
        /// Allowed for Super Admins and HR roles only.
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> UpdateAsync([FromBody] PreofferUpdateInDto dto, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (dto == null)
                return BadRequest("Invalid update payload.");
            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
                return await UpdateDocumentAsync(dto, ct);

            //if (await _user.HasPermissionAsync(userId, _options.Onboarding.DocumentsManage, ct))
            //{
            //    if (dto.CompanyId != loggedCompanyId)
            //        throw new ForbiddenException("You can only update and configure Pre-offer documents for your assigned company.");
            //    return await UpdateDocumentAsync(dto, ct);
            //}


            throw new ForbiddenException("You do not have permission to update Pre-offer Company Documents.");
        }

        private async Task<IActionResult> UpdateDocumentAsync(PreofferUpdateInDto dto, CancellationToken ct)
        {
            var result = await _preofferCompanyDocumentService.UpdatePreofferCompanyDocument(dto, ct);
            return result
                ? Ok("Pre-offer company document updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to update Pre-offer company document.");
        }

        #endregion

        #region Deactivate Preoffer Company Document

        /// <summary>
        /// Deactivates (soft deletes) a Pre-offer Company Document mapping.
        /// Allowed for Super Admins and HR roles only.
        /// </summary>
        [HttpDelete("deactivate/{id}")]
        public async Task<IActionResult> DeactivateAsync(long id, [FromQuery] string reason, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
                return await DeactivateDocumentAsync(id, reason, ct);

            //if (await _user.HasPermissionAsync(userId, _options.Onboarding.DocumentsManage, ct))
            //{
            //    var dto = await _preofferCompanyDocumentService.GetPreofferCompanyDocumentByIdAsync(id, ct);
            //    if (dto.CompanyId != loggedCompanyId)
            //        throw new ForbiddenException("You can only update and configure Pre-offer documents for your assigned company.");
            //    return await DeactivateDocumentAsync(id, reason, ct);
            //}


            throw new ForbiddenException("You do not have permission to deactivate Pre-offer company documents.");
        }

        private async Task<IActionResult> DeactivateDocumentAsync(long id, string reason, CancellationToken ct)
        {
            var result = await _preofferCompanyDocumentService.DeactivatePreofferCompanyDocumentAsync(id, reason, ct);
            return result
                ? Ok("Pre-offer company document deactivated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to deactivate Pre-offer company document.");
        }

        #endregion

        #region Get Preoffer Company Document List

        /// <summary>
        /// Retrieves all Pre-offer Company Documents for a given company.
        /// Accessible by all roles for onboarding and document mapping.
        /// </summary>
        [HttpGet("get-by-company/{companyId:guid}")]
        public async Task<IActionResult> GetByCompanyAsync(Guid companyId, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (companyId == Guid.Empty)
                return BadRequest("Invalid company ID.");
            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
                return await GetByCompanyAsyncInternal(companyId, ct);
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsManage, ct) ||
                await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsView, ct))
            {
                if (companyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view Pre-offer documents for your assigned company.");
                return await GetByCompanyAsyncInternal(companyId, ct);
            }
            throw new ForbiddenException("You do not have permission to view Pre-offer documents.");
        }

        private async Task<IActionResult> GetByCompanyAsyncInternal(Guid companyId, CancellationToken ct)
        {
            var result = await _preofferCompanyDocumentService.GetPreofferCompanyDocumentsByCompanyIdAsync(companyId, ct);
            //if (result == null || !result.Any())
            //    return NotFound("No Pre-offer company documents found for this company.");
            return Ok(result);
        }

        /// <summary>
        /// Retrieves all Pre-offer Company Documents with master and type details.
        /// Accessible by all roles for onboarding display and reporting.
        /// </summary>
        [HttpGet("get-by-company-with-master/{companyId:guid}/{type?}")]
        public async Task<IActionResult> GetByCompanyWithMasterAsync(Guid companyId,string? type, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (companyId == Guid.Empty)
                return BadRequest("Invalid company ID.");
            var loggedCompanyId = _user.CompanyId();
            var isSuperAdmin = await _permissionValidator.IsSuperAdmin(userId, ct);
            if (isSuperAdmin)
                return await GetByCompanyWithMasterAsyncInternal(companyId,type, ct);
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsManage, ct) ||
                await _user.HasPermissionAsync(userId, PermissionConstants.Onboarding.DocumentsView, ct))
            {
                if (companyId != loggedCompanyId)
                    throw new ForbiddenException("You can only view Pre-offer documents for your assigned company.");
                return await GetByCompanyWithMasterAsyncInternal(companyId,type, ct);
            }
            throw new ForbiddenException("You do not have permission to view Pre-offer documents.");
        }

        private async Task<IActionResult> GetByCompanyWithMasterAsyncInternal(Guid companyId,string? type, CancellationToken ct)
        {
            var result = await _preofferCompanyDocumentService.GetPreofferCompanyDocumentsWithMasterAsync(companyId, type, ct);
            //if (result == null || !result.Any())
            //    return NotFound("No Pre-offer company documents with master details found.");
            return Ok(result);
        }

        #endregion
    }
}
