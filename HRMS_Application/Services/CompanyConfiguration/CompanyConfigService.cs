using HRMS_Application.Interfaces.CompanyConfiguration;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.CompanyConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CompanyConfiguration
{
    public sealed class CompanyConfigService : ICompanyConfigService
    {
        private readonly ICompanyConfigRepository _repo;

        public CompanyConfigService(ICompanyConfigRepository repo)
        {
            _repo = repo;
        }

        public Task<CompanyConfig?> GetAsync(Guid companyId, CancellationToken ct)
            => _repo.GetAsync(companyId, ct);

        public Task<AttendanceSource> GetAttendanceSourceAsync(
            Guid companyId,
            CancellationToken ct)
            => _repo.GetAttendanceSourceAsync(companyId, ct);

        public async Task UpsertAsync(
            CompanyConfig config,
            int actorUserId,
            CancellationToken ct)
        {
            if (config.CompanyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.");

            config.UpdatedBy = actorUserId;
            config.UpdatedAt = DateTime.UtcNow;

            AppLogger.Info(
                $"[CompanyConfig] Upsert | Company={config.CompanyId} | Source={config.AttendanceSource}");

            await _repo.UpsertAsync(config, ct);
        }
    }
}
