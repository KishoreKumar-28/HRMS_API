using HRMS_Application.Interfaces.Email;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Security;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers.Email
{
    /// <summary>  
    /// Controller for managing email configurations.  
    /// </summary>  
    [Route("api/[controller]")]
    [ApiController]
    public sealed class EmailConfigurationController : ControllerBase
    {
        private readonly IEmailConfigurationService _service;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        public EmailConfigurationController(
            IEmailConfigurationService service,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _service = service;
            _me = me;
            _permissions = permissions.Value;
        }

        /// <summary>  
        /// Creates a new email configuration.  
        /// Super Admin → must specify companyId.  
        /// Other users → companyId and branchId will be taken from token.  
        /// </summary>  
        [HttpPost]
        public async Task<IActionResult> Save([FromBody] EmailConfigurationDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var canManage = await _me.HasPermissionAsync(uid, _permissions.EmailConfiguration.EmailConfigManage, ct);

            if (!canManage)
                throw new SecurityException("You do not have permission to manage email configurations.");

            if (_me.IsSuperAdmin())
            {
                if (dto.CompanyId == Guid.Empty)
                    throw new ArgumentException("CompanyId is mandatory for Super Admin.");
            }
            else
            {
                dto.CompanyId = _me.CompanyId();
                dto.BranchId = (short)_me.BranchId();
            }

            AppLogger.Info($"[Controller] Creating EmailConfiguration for user {uid}, Company={dto.CompanyId}, Branch={dto.BranchId}");
            var result = await _service.SaveAsync(dto, uid, ct);
            return Ok(result);
        }


        /// <summary>  
        /// Retrieves email configurations based on the provided parameters.  
        /// </summary>  
        /// <param name="id">The unique identifier of the email configuration (optional).</param>  
        /// <param name="companyId">The unique identifier of the company (optional).</param>  
        /// <param name="branchId">The unique identifier of the branch (optional).</param>  
        /// <param name="ct">The cancellation token for the operation.</param>  
        /// <returns>An IActionResult containing the requested email configurations.</returns>  
        [HttpGet]
        public async Task<IActionResult> Get(
            [FromQuery] long? id,
            [FromQuery] Guid? companyId,
            [FromQuery] short? branchId,
            CancellationToken ct)
        {

            var uid = _me.UserIdInt();
            var isSuperAdmin = _me.IsSuperAdmin();
            var canView = await _me.HasPermissionAsync(uid, _permissions.EmailConfiguration.EmailConfigManage, ct);
            if (!isSuperAdmin && !canView)
                throw new SecurityException("You do not have permission to view email configurations.");

            Guid finalCompanyId;
            short? finalBranchId = branchId;
            if (isSuperAdmin)
            {
                if (companyId == null)
                {
                    AppLogger.Info("[Controller] Super Admin fetching ALL company email configurations");
                    finalCompanyId = Guid.Empty;
                }
                else
                {
                    finalCompanyId = companyId.Value;
                    AppLogger.Info($"[Controller] Super Admin fetching Company={finalCompanyId}, Branch={branchId}");
                }
            }
            else
            {
                finalCompanyId = _me.CompanyId();
                finalBranchId = (short)_me.BranchId();

                if (companyId.HasValue && companyId != finalCompanyId)
                    throw new SecurityException("Access denied for the specified company.");
                if (branchId.HasValue && branchId != finalBranchId)
                    throw new SecurityException("Access denied for the specified branch.");

                AppLogger.Info($"[Controller] User fetching own company/branch EmailConfiguration: Company={finalCompanyId}, Branch={finalBranchId}");
            }

            var result = await _service.GetAsync(id, finalCompanyId, finalBranchId, ct);
            return Ok(result);
        }
        /// <summary>  
        /// Updates an existing email configuration. (Super Admin or permitted users)  
        /// </summary>  
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(long id, [FromBody] EmailConfigurationDto dto, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var canManage = await _me.HasPermissionAsync(uid, _permissions.EmailConfiguration.EmailConfigManage, ct);
            if (!canManage)
                throw new SecurityException("You do not have permission to update email configurations.");

            if (!_me.IsSuperAdmin())
            {
                dto.CompanyId = _me.CompanyId();
                dto.BranchId = (short)_me.BranchId();
            }

            AppLogger.Info($"[Controller] Updating EmailConfigurationId={id} by user {uid}");
            var result = await _service.UpdateAsync(id, dto, uid, ct);
            return Ok(result);
        }

        /// <summary>  
        /// Soft deletes an email configuration. (Super Admin or permitted users)  
        /// </summary>  
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> SoftDelete(long id, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var canManage = await _me.HasPermissionAsync(uid, _permissions.EmailConfiguration.EmailConfigManage, ct);
            if (!canManage)
                throw new SecurityException("You do not have permission to delete email configurations.");

            AppLogger.Info($"[Controller] Soft deleting EmailConfigurationId={id} by user {uid}");
            var success = await _service.SoftDeleteAsync(id, uid, ct);
            return Ok(new { Success = success });
        }
    }
}
