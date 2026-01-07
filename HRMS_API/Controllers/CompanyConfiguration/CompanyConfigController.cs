using HRMS_Application.Interfaces.CompanyConfiguration;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.CompanyConfiguration;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.CompanyConfiguration
{
    /// <summary>
    /// Controller for managing company-level configuration such as attendance source and branding.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/company/config")]
    public sealed class CompanyConfigController : ControllerBase
    {
        private readonly ICompanyConfigService _svc;
        private readonly CurrentUserAccessor _me;
        private readonly PermissionSettings _permissions;

        public CompanyConfigController(
            ICompanyConfigService svc,
            CurrentUserAccessor me,
            IOptions<PermissionSettings> permissions)
        {
            _svc = svc;
            _me = me;
            _permissions = permissions.Value;
        }

        [HttpGet("{companyId:guid}")]
        public async Task<IActionResult> Get(Guid companyId, CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Company.ManageConfig, ct))
                throw new SecurityException("You do not have permission to view company configuration.");

            AppLogger.Info($"[CompanyConfig] Get | Company={companyId} | By={uid}");

            var dto = await _svc.GetAsync(companyId, ct);
            return dto is null ? NotFound() : Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Upsert(
            [FromBody] CompanyConfigUpsertDto dto,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            if (!await _me.HasPermissionAsync(uid, _permissions.Company.ManageConfig, ct))
                throw new SecurityException("You do not have permission to manage company configuration.");

            Validate(dto);

            AppLogger.Info($"[CompanyConfig] Upsert | Company={dto.CompanyId} | By={uid}");

            await _svc.UpsertAsync(dto, uid, ct);
            return Ok(new {message = "Company Configuration Updated successfully"});
        }

        // ---- helpers ----

        private static void Validate(CompanyConfigUpsertDto dto)
        {
            if (dto is null) throw new ArgumentNullException(nameof(dto));
            if (dto.CompanyId == Guid.Empty) throw new ArgumentException("CompanyId is required.");
            if (!Enum.IsDefined(typeof(AttendanceSource), dto.AttendanceSource))
                throw new ArgumentException("Invalid AttendanceSource value.");
        }

        private static void RequireReason(string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
                throw new ArgumentException("X-Reason header is required (min 3 chars).");
        }
    }
}
