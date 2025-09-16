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
    public sealed class AttendanceDeviceService : IAttendanceDeviceService
    {
        private readonly IAttendanceDeviceRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly HRMSDbContext _db;

        public AttendanceDeviceService(
            IAttendanceDeviceRepository repo,
            IAuditRepository audit,
            HRMSDbContext db)
        {
            _repo = repo;
            _audit = audit;
            _db = db;
        }

        public async Task<IReadOnlyList<AttendanceDeviceOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Debug($"[Service] Listing Devices. IsActive={isActive}, Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e => new AttendanceDeviceOutDto(
                e.DeviceId, e.DeviceName, e.DeviceTypeId, e.IsActive)).ToList();
        }

        public async Task<AttendanceDeviceOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Debug($"[Service] Fetching Device Id={id}");

            var entity = await _repo.GetAsync(id, ct);

            return entity is null
                ? null
                : new AttendanceDeviceOutDto(entity.DeviceId, entity.DeviceName, entity.DeviceTypeId, entity.IsActive);
        }

        public async Task<AttendanceDeviceOutDto> CreateAsync(AttendanceDeviceCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.DeviceName, 100, nameof(dto.DeviceName));
            Guard.Positive(dto.DeviceTypeId, nameof(dto.DeviceTypeId));

            AppLogger.Info($"[Service] Creating Device={dto.DeviceName}, By={createdBy}");

            var entity = new AttendanceDevice
            {
                DeviceName = dto.DeviceName,
                DeviceTypeId = dto.DeviceTypeId,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.CreateAsync(entity, ct);

            await _audit.AddAsync("AttendanceDevice", entity.DeviceId.ToString(),
                null, entity, $"[CREATE] {reasonText.Trim()}", createdBy, ct);

            await tx.CommitAsync(ct);

            return new AttendanceDeviceOutDto(entity.DeviceId, entity.DeviceName, entity.DeviceTypeId, entity.IsActive);
        }

        public async Task<AttendanceDeviceOutDto> UpdateAsync(int id, AttendanceDeviceUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.DeviceName, 100, nameof(dto.DeviceName));
            Guard.Positive(dto.DeviceTypeId, nameof(dto.DeviceTypeId));

            AppLogger.Info($"[Service] Updating Device Id={id}, By={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Device not found.");
            var old = new { entity.DeviceId, entity.DeviceName, entity.DeviceTypeId, entity.IsActive };

            entity.DeviceName = dto.DeviceName;
            entity.DeviceTypeId = dto.DeviceTypeId;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("AttendanceDevice", entity.DeviceId.ToString(),
                old, entity, $"[UPDATE] {reasonText.Trim()}", editedBy, ct);

            await tx.CommitAsync(ct);

            return new AttendanceDeviceOutDto(entity.DeviceId, entity.DeviceName, entity.DeviceTypeId, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"[Service] Activating Device Id={id}, Active={active}, By={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Device not found.");
            var old = new { entity.DeviceId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("AttendanceDevice", entity.DeviceId.ToString(),
                old, new { entity.DeviceId, entity.IsActive },
                $"[ACTIVATE] {reasonText.Trim()}", editedBy, ct);

            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Warn($"[Service] Deleting Device Id={id}, By={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Device not found.");
            if (!entity.IsActive) return;

            var old = new { entity.DeviceId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.DeleteAsync(entity, ct);

            await _audit.AddAsync("AttendanceDevice", entity.DeviceId.ToString(),
                old, new { entity.DeviceId, entity.IsActive },
                $"[DELETE] {reasonText.Trim()}", editedBy, ct);

            await tx.CommitAsync(ct);
        }
    }
}
