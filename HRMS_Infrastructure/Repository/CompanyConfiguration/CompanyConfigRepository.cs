using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.CompanyConfiguration;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.CompanyConfiguration
{
    public sealed class CompanyConfigRepository : ICompanyConfigRepository
    {
        private readonly HRMSDbContext _db;

        public CompanyConfigRepository(HRMSDbContext db)
        {
            _db = db;
        }

        public async Task<CompanyConfig?> GetAsync(Guid companyId, CancellationToken ct)
        {
            return await _db.CompanyConfigs
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.CompanyId == companyId && x.IsActive,
                    ct);
        }

        public async Task<AttendanceSource> GetAttendanceSourceAsync(
            Guid companyId,
            CancellationToken ct)
        {
            var source = await _db.CompanyConfigs
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId && x.IsActive)
                .Select(x => (AttendanceSource)x.AttendanceSource)
                .FirstOrDefaultAsync(ct);

            // SAFE DEFAULT
            return source == 0 ? AttendanceSource.Hybrid : source;
        }

        public async Task UpsertAsync(CompanyConfig config, CancellationToken ct)
        {
            var existing =
                await _db.CompanyConfigs
                    .FirstOrDefaultAsync(x => x.CompanyId == config.CompanyId, ct);

            if (existing == null)
            {
                _db.CompanyConfigs.Add(config);
            }
            else
            {
                existing.AttendanceSource = config.AttendanceSource;
                existing.LogoUrl = config.LogoUrl;
                existing.BannerUrl = config.BannerUrl;
                existing.BackdropUrl = config.BackdropUrl;
                existing.FaviconUrl = config.FaviconUrl;
                existing.IsActive = config.IsActive;
                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = config.UpdatedBy;
            }

            await _db.SaveChangesAsync(ct);
        }
    }
}
