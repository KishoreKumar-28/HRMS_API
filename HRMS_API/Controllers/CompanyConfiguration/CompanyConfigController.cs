using HRMS_Application.Interfaces.CompanyConfiguration;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.CompanyConfiguration;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.CompanyConfiguration
{
    [Authorize]
    [ApiController]
    [Route("api/company/config")]
    public sealed class CompanyConfigController : ControllerBase
    {
        private readonly ICompanyConfigService _svc;
        private readonly CurrentUserAccessor _me;

        public CompanyConfigController(
            ICompanyConfigService svc,
            CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        [HttpGet("{companyId:guid}")]
        public async Task<IActionResult> Get(Guid companyId, CancellationToken ct)
        {
            var config = await _svc.GetAsync(companyId, ct);
            if (config == null) return NotFound();

            return Ok(new CompanyConfigDto(
                config.CompanyId,
                (AttendanceSource)config.AttendanceSource,
                config.LogoUrl,
                config.BannerUrl,
                config.BackdropUrl,
                config.FaviconUrl
            ));
        }

        [HttpPost]
        public async Task<IActionResult> Upsert(
            [FromBody] CompanyConfigDto dto,
            CancellationToken ct)
        {
            var uid = _me.UserIdInt();

            var entity = new CompanyConfig
            {
                CompanyId = dto.CompanyId,
                AttendanceSource = (short)dto.AttendanceSource,
                LogoUrl = dto.LogoUrl,
                BannerUrl = dto.BannerUrl,
                BackdropUrl = dto.BackdropUrl,
                FaviconUrl = dto.FaviconUrl,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = uid
            };

            await _svc.UpsertAsync(entity, uid, ct);
            return Ok();
        }
    }
}
