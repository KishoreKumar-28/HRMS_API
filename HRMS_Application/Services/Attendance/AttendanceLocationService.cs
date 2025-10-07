using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceLocationService : IAttendanceLocationService
    {
        private readonly IAttendanceLocationRepository _repo;

        public AttendanceLocationService(IAttendanceLocationRepository repo)
        {
            _repo = repo;
        }

        public async Task<IReadOnlyList<LocationOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendanceLocationService.ListAsync | IsActive={isActive}, Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e => new LocationOutDto(
                e.LocationId, e.LocationName, e.Latitude, e.Longitude,
                e.RadiusMeters, e.IsGeoFencingEnabled, e.IsActive)).ToList();
        }

        public async Task<LocationOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var entity = await _repo.GetAsync(id, ct);
            return entity is null
                ? null
                : new LocationOutDto(entity.LocationId, entity.LocationName, entity.Latitude,
                    entity.Longitude, entity.RadiusMeters, entity.IsGeoFencingEnabled, entity.IsActive);
        }

        public async Task<LocationOutDto> CreateAsync(LocationCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.LocationName, 100, nameof(dto.LocationName));
            Guard.GeoFence(dto.IsGeoFencingEnabled, dto.Latitude, dto.Longitude, dto.RadiusMeters);

            var name = dto.LocationName.Trim();

            if (await _repo.ExistsByNameAsync(name, null, ct))
                throw new InvalidOperationException("Active record with same Location Name already exists.");

            var entity = new AttendanceLocation
            {
                LocationName = name,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                RadiusMeters = dto.RadiusMeters,
                IsGeoFencingEnabled = dto.IsGeoFencingEnabled,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.CreateAsync(entity, reasonText, createdBy, ct);
            return new LocationOutDto(entity.LocationId, entity.LocationName, entity.Latitude,
                entity.Longitude, entity.RadiusMeters, entity.IsGeoFencingEnabled, entity.IsActive);
        }

        public async Task<LocationOutDto> UpdateAsync(int id, LocationUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.LocationName, 100, nameof(dto.LocationName));
            Guard.GeoFence(dto.IsGeoFencingEnabled, dto.Latitude, dto.Longitude, dto.RadiusMeters);

            var name = dto.LocationName.Trim();

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Location not found.");

            if (await _repo.ExistsByNameAsync(name, id, ct))
                throw new InvalidOperationException("Active record with same Location Name already exists.");

            var old = new AttendanceLocation
            {
                LocationId = entity.LocationId,
                LocationName = entity.LocationName,
                Latitude = entity.Latitude,
                Longitude = entity.Longitude,
                RadiusMeters = entity.RadiusMeters,
                IsGeoFencingEnabled = entity.IsGeoFencingEnabled,
                IsActive = entity.IsActive
            };

            entity.LocationName = name;
            entity.Latitude = dto.Latitude;
            entity.Longitude = dto.Longitude;
            entity.RadiusMeters = dto.RadiusMeters;
            entity.IsGeoFencingEnabled = dto.IsGeoFencingEnabled;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            entity = await _repo.UpdateAsync(old, entity, reasonText, editedBy, ct);
            return new LocationOutDto(entity.LocationId, entity.LocationName, entity.Latitude,
                entity.Longitude, entity.RadiusMeters, entity.IsGeoFencingEnabled, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Location not found.");
            var old = new AttendanceLocation { LocationId = entity.LocationId, IsActive = entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.ActivateAsync(old, entity, reasonText, editedBy, ct);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Location not found.");
            if (!entity.IsActive) return;

            var old = new AttendanceLocation { LocationId = entity.LocationId, IsActive = entity.IsActive };

            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(old, entity, reasonText, editedBy, ct);
        }
    }
}
