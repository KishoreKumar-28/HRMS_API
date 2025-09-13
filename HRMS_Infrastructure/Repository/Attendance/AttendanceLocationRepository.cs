using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendanceLocationRepository : IAttendanceLocationRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _reason;

        public AttendanceLocationRepository(HRMSDbContext db, IAuditRepository reason)
        {
            _db = db;
            _reason = reason;
        }

        public async Task<IReadOnlyList<LocationOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Debug("[Repository] Listing AttendanceLocations");

            var qry = _db.AttendanceLocations.AsNoTracking().AsQueryable();
            if (isActive is not null) qry = qry.Where(x => x.IsActive == isActive);
            if (!string.IsNullOrWhiteSpace(q)) qry = qry.Where(x => x.LocationName.Contains(q));

            return await qry.OrderBy(x => x.LocationName)
                .Select(e => new LocationOutDto(e.LocationId, e.LocationName, e.Latitude, e.Longitude, e.RadiusMeters, e.IsGeoFencingEnabled, e.IsActive))
                .ToListAsync(ct);
        }

        public async Task<LocationOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Debug($"[Repository] Fetching AttendanceLocation Id={id}");

            var e = await _db.AttendanceLocations.AsNoTracking().FirstOrDefaultAsync(x => x.LocationId == id, ct);
            return e is null ? null : new LocationOutDto(e.LocationId, e.LocationName, e.Latitude, e.Longitude, e.RadiusMeters, e.IsGeoFencingEnabled, e.IsActive);
        }

        public async Task<LocationOutDto> CreateAsync(LocationCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"[Repository] Inserting AttendanceLocation {dto.LocationName}, By={createdBy}");

            var e = new AttendanceLocation
            {
                LocationName = dto.LocationName,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                RadiusMeters = dto.RadiusMeters,
                IsGeoFencingEnabled = dto.IsGeoFencingEnabled,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.AttendanceLocations.Add(e);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceLocations", e.LocationId.ToString(), null, e, $"[CREATE] {reasonText}", createdBy, ct);
            await tx.CommitAsync(ct);

            AppLogger.Info($"[Repository] Location {e.LocationId} created successfully.");
            return new LocationOutDto(e.LocationId, e.LocationName, e.Latitude, e.Longitude, e.RadiusMeters, e.IsGeoFencingEnabled, e.IsActive);
        }

        public async Task<LocationOutDto> UpdateAsync(int id, LocationUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"[Repository] Updating AttendanceLocation {id}, By={editedBy}");

            var e = Guard.EnsureFound(
                await _db.AttendanceLocations.FirstOrDefaultAsync(x => x.LocationId == id, ct),
                "Location not found.");

            var old = new { e.LocationId, e.LocationName, e.Latitude, e.Longitude, e.RadiusMeters, e.IsGeoFencingEnabled, e.IsActive };
            e.LocationName = dto.LocationName;
            e.Latitude = dto.Latitude;
            e.Longitude = dto.Longitude;
            e.RadiusMeters = dto.RadiusMeters;
            e.IsGeoFencingEnabled = dto.IsGeoFencingEnabled;
            e.IsActive = dto.IsActive;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceLocations", e.LocationId.ToString(), old, e, $"[UPDATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);

            AppLogger.Info($"[Repository] Location {id} updated successfully.");
            return new LocationOutDto(e.LocationId, e.LocationName, e.Latitude, e.Longitude, e.RadiusMeters, e.IsGeoFencingEnabled, e.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"[Repository] Activating AttendanceLocation {id}, Active={active}, By={editedBy}");

            var e = Guard.EnsureFound(
                await _db.AttendanceLocations.FirstOrDefaultAsync(x => x.LocationId == id, ct),
                "Location not found.");

            var old = new { e.LocationId, e.IsActive };
            e.IsActive = active;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceLocations", e.LocationId.ToString(), old, new { e.LocationId, e.IsActive }, $"[ACTIVATE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);

            AppLogger.Info($"[Repository] Location {id} activate/deactivate successful.");
        }

        public async Task SoftDeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Warn($"[Repository] Soft deleting AttendanceLocation {id}, By={editedBy}");

            var e = Guard.EnsureFound(
                await _db.AttendanceLocations.FirstOrDefaultAsync(x => x.LocationId == id, ct),
                "Location not found.");

            if (!e.IsActive) return;

            var old = new { e.LocationId, e.IsActive };
            e.IsActive = false;
            e.EditedBy = editedBy;
            e.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _db.SaveChangesAsync(ct);
            await _reason.AddAsync("AttendanceLocations", e.LocationId.ToString(), old, new { e.LocationId, e.IsActive }, $"[DELETE] {reasonText}", editedBy, ct);
            await tx.CommitAsync(ct);

            AppLogger.Info($"[Repository] Location {id} soft deleted successfully.");
        }
    }
}
