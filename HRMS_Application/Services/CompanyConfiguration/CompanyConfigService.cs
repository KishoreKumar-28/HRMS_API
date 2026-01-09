using HRMS_Application.Interfaces.CompanyConfiguration;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.CompanyConfiguration;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.CompanyConfiguration;

namespace HRMS_Application.Services.CompanyConfiguration
{
    public sealed class CompanyConfigService : ICompanyConfigService
    {
        private readonly ICompanyConfigRepository _repo;

        public CompanyConfigService(ICompanyConfigRepository repo)
        {
            _repo = repo;
        }

        public async Task<CompanyConfigDto?> GetAsync(Guid companyId, CancellationToken ct)
        {

            var entity = await _repo.GetAsync(companyId, ct);
            return entity is null
                ? null
                : CompanyConfigDto.From(entity);
        }

        public Task<AttendanceSource> GetAttendanceSourceAsync(Guid companyId, CancellationToken ct)
            => _repo.GetAttendanceSourceAsync(companyId, ct);

        public async Task UpsertAsync(
            CompanyConfigUpsertDto dto,
            int actorUserId,
            CancellationToken ct)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(actorUserId, nameof(actorUserId));

            var entity = new CompanyConfig
            {
                CompanyId = dto.CompanyId,
                AttendanceSource = (short)dto.AttendanceSource,
                LogoUrl = dto.LogoUrl,
                BannerUrl = dto.BannerUrl,
                BackdropUrl = dto.BackdropUrl,
                FaviconUrl = dto.FaviconUrl,
                PrimaryColor = dto.PrimaryColor,
                SecondaryColor = dto.SecondaryColor,
                IsActive = true,
                UpdatedBy = actorUserId,
                UpdatedAt = DateTime.UtcNow
            };

            AppLogger.Info($"[CompanyConfig] Upsert Service | Company={dto.CompanyId}");

            await _repo.UpsertAsync(entity, actorUserId, ct);
        }
    }
}
