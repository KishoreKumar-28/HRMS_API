using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.Logging; // ✅ Added
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceLocationService : IAttendanceLocationService
    {
        private readonly IAttendanceLocationRepository _repo;
        public AttendanceLocationService(IAttendanceLocationRepository repo) => _repo = repo;

        public Task<IReadOnlyList<LocationOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Listing Locations. IsActive={isActive}, Query={q}");
            return _repo.ListAsync(isActive, q, ct);
        }

        public Task<LocationOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Getting Location {id}");
            Guard.Positive(id, nameof(id));
            return _repo.GetAsync(id, ct);
        }

        public Task<LocationOutDto> CreateAsync(LocationCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Creating Location={dto.LocationName}, By={createdBy}, Reason={reasonText}");
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.LocationName, 100, nameof(dto.LocationName));
            Guard.GeoFence(dto.IsGeoFencingEnabled, dto.Latitude, dto.Longitude, dto.RadiusMeters);
            return _repo.CreateAsync(dto, createdBy, reasonText.Trim(), ct);
        }

        public Task<LocationOutDto> UpdateAsync(int id, LocationUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Updating Location={id}, By={editedBy}, Reason={reasonText}");
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.LocationName, 100, nameof(dto.LocationName));
            Guard.GeoFence(dto.IsGeoFencingEnabled, dto.Latitude, dto.Longitude, dto.RadiusMeters);
            return _repo.UpdateAsync(id, dto, editedBy, reasonText.Trim(), ct);
        }

        public Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Info($"[Service] Activating Location={id}, Active={active}, By={editedBy}, Reason={reasonText}");
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            return _repo.ActivateAsync(id, active, editedBy, reasonText.Trim(), ct);
        }

        public Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            AppLogger.Warn($"[Service] Deleting Location={id}, By={editedBy}, Reason={reasonText}");
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            return _repo.SoftDeleteAsync(id, editedBy, reasonText.Trim(), ct);
        }
    }
}
