using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.CompanyConfiguration;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.CompanyConfiguration
{
    public sealed class CompanyConfigRepository : ICompanyConfigRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;

        public CompanyConfigRepository(HRMSDbContext db, IAuditRepository audit)
        {
            _db = db;
            _audit = audit;
        }

        public Task<CompanyConfig?> GetAsync(Guid companyId, CancellationToken ct)
            => _db.CompanyConfigs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CompanyId == companyId && x.IsActive, ct);

        public async Task<AttendanceSource> GetAttendanceSourceAsync(Guid companyId, CancellationToken ct)
        {
            var src = await _db.CompanyConfigs
                .AsNoTracking()
                .Where(x => x.CompanyId == companyId && x.IsActive)
                .Select(x => (AttendanceSource)x.AttendanceSource)
                .FirstOrDefaultAsync(ct);

            return src == 0 ? AttendanceSource.Hybrid : src;
        }

        public async Task UpsertAsync(
            CompanyConfig entity,
            int userId,
            CancellationToken ct)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var existing =
                await _db.CompanyConfigs
                    .FirstOrDefaultAsync(x => x.CompanyId == entity.CompanyId, ct);

            if (existing == null)
            {
                entity.CreatedAt = DateTime.UtcNow;
                entity.CreatedBy = userId;

                _db.CompanyConfigs.Add(entity);
                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync(
                    "CompanyConfig",
                    entity.CompanyId.ToString(),
                    null,
                    entity,
                    "[CREATE] Company Configuration created successfully",
                    userId,
                    ct);
            }
            else
            {
                var old = new
                {
                    existing.AttendanceSource,
                    existing.LogoUrl,
                    existing.BannerUrl,
                    existing.BackdropUrl,
                    existing.FaviconUrl,
                    existing.PrimaryColor,
                    existing.SecondaryColor,
                    existing.IsActive
                };

                existing.AttendanceSource = entity.AttendanceSource;
                existing.LogoUrl = entity.LogoUrl;
                existing.BannerUrl = entity.BannerUrl;
                existing.BackdropUrl = entity.BackdropUrl;
                existing.FaviconUrl = entity.FaviconUrl;
                existing.PrimaryColor = entity.PrimaryColor;
                existing.SecondaryColor = entity.SecondaryColor;
                existing.UpdatedAt = DateTime.UtcNow;
                existing.UpdatedBy = userId;

                await _db.SaveChangesAsync(ct);

                await _audit.AddAsync(
                    "CompanyConfig",
                    entity.CompanyId.ToString(),
                    old,
                    existing,
                    "[UPDATE] Company Configuration updated successfully",
                    userId,
                    ct);
            }

            await tx.CommitAsync(ct);
        }
    }
}
