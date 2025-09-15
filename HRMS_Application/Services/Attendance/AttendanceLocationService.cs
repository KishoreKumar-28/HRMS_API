using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceLocationService : IAttendanceLocationService
    {
        private readonly IAttendanceLocationRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly HRMSDbContext _db;

        public AttendanceLocationService(
            IAttendanceLocationRepository repo,
            IAuditRepository audit,
            HRMSDbContext db)
        {
            _repo = repo;
            _audit = audit;
            _db = db;
        }

        public async Task<IReadOnlyList<LocationOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Listing Locations. IsActive={isActive}, Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e => new LocationOutDto(
                e.LocationId, e.LocationName, e.Latitude, e.Longitude,
                e.RadiusMeters, e.IsGeoFencingEnabled, e.IsActive)).ToList();
        }

        public async Task<LocationOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Debug($"[Service] Fetching Location Id={id}");

            var entity = await _repo.GetAsync(id, ct);

            return entity is null
                ? null
                : new LocationOutDto(entity.LocationId, entity.LocationName,
                    entity.Latitude, entity.Longitude, entity.RadiusMeters,
                    entity.IsGeoFencingEnabled, entity.IsActive);
        }

        public async Task<LocationOutDto> CreateAsync(LocationCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.LocationName, 100, nameof(dto.LocationName));
            Guard.GeoFence(dto.IsGeoFencingEnabled, dto.Latitude, dto.Longitude, dto.RadiusMeters);

            AppLogger.Info($"[Service] Creating Location={dto.LocationName}, By={createdBy}");

            var entity = new AttendanceLocation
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
            entity = await _repo.CreateAsync(entity, ct);

            await _audit.AddAsync("AttendanceLocations", entity.LocationId.ToString(),
                null, entity, $"[CREATE] {reasonText.Trim()}", createdBy, ct);

            await tx.CommitAsync(ct);

            return new LocationOutDto(entity.LocationId, entity.LocationName,
                entity.Latitude, entity.Longitude, entity.RadiusMeters,
                entity.IsGeoFencingEnabled, entity.IsActive);
        }

        public async Task<LocationOutDto> UpdateAsync(int id, LocationUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.LocationName, 100, nameof(dto.LocationName));
            Guard.GeoFence(dto.IsGeoFencingEnabled, dto.Latitude, dto.Longitude, dto.RadiusMeters);

            AppLogger.Info($"[Service] Updating Location Id={id}, By={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Location not found.");
            var old = new { entity.LocationId, entity.LocationName, entity.Latitude, entity.Longitude, entity.RadiusMeters, entity.IsGeoFencingEnabled, entity.IsActive };

            entity.LocationName = dto.LocationName;
            entity.Latitude = dto.Latitude;
            entity.Longitude = dto.Longitude;
            entity.RadiusMeters = dto.RadiusMeters;
            entity.IsGeoFencingEnabled = dto.IsGeoFencingEnabled;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("AttendanceLocations", entity.LocationId.ToString(),
                old, entity, $"[UPDATE] {reasonText.Trim()}", editedBy, ct);

            await tx.CommitAsync(ct);

            return new LocationOutDto(entity.LocationId, entity.LocationName,
                entity.Latitude, entity.Longitude, entity.RadiusMeters,
                entity.IsGeoFencingEnabled, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"[Service] Activating Location Id={id}, Active={active}, By={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Location not found.");
            var old = new { entity.LocationId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("AttendanceLocations", entity.LocationId.ToString(),
                old, new { entity.LocationId, entity.IsActive },
                $"[ACTIVATE] {reasonText.Trim()}", editedBy, ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Warn($"[Service] Deleting Location Id={id}, By={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Location not found.");
            if (!entity.IsActive) return;

            var old = new { entity.LocationId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.DeleteAsync(entity, ct);

            await _audit.AddAsync("AttendanceLocations", entity.LocationId.ToString(),
                old, new { entity.LocationId, entity.IsActive },
                $"[DELETE] {reasonText.Trim()}", editedBy, ct);

            await tx.CommitAsync(ct);
        }
    }
}
