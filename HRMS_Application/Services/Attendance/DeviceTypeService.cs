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
    public sealed class DeviceTypeService : IDeviceTypeService
    {
        private readonly IDeviceTypeRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly HRMSDbContext _db;

        public DeviceTypeService(IDeviceTypeRepository repo, IAuditRepository audit, HRMSDbContext db)
        {
            _repo = repo;
            _audit = audit;
            _db = db;
        }

        public async Task<IReadOnlyList<DeviceTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"DeviceTypeService.ListAsync | IsActive={isActive} Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e => new DeviceTypeOutDto(e.DeviceTypeId, e.DeviceTypeCode, e.DeviceTypeName, e.IsActive)).ToList();
        }

        public async Task<DeviceTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Info($"DeviceTypeService.GetAsync | Id={id}");

            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null : new DeviceTypeOutDto(entity.DeviceTypeId, entity.DeviceTypeCode, entity.DeviceTypeName, entity.IsActive);
        }

        public async Task<DeviceTypeOutDto> CreateAsync(DeviceTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.DeviceTypeCode, 30, nameof(dto.DeviceTypeCode));
            Guard.Name(dto.DeviceTypeName, 100, nameof(dto.DeviceTypeName));

            AppLogger.Info($"DeviceTypeService.CreateAsync | Code={dto.DeviceTypeCode} Name={dto.DeviceTypeName} User={createdBy}");

            var entity = new DeviceTypeMaster
            {
                DeviceTypeCode = dto.DeviceTypeCode,
                DeviceTypeName = dto.DeviceTypeName,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.CreateAsync(entity, ct);

            await _audit.AddAsync("DeviceTypeMaster", entity.DeviceTypeId.ToString(), null, entity, $"[CREATE] {reasonText.Trim()}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new DeviceTypeOutDto(entity.DeviceTypeId, entity.DeviceTypeCode, entity.DeviceTypeName, entity.IsActive);
        }

        public async Task<DeviceTypeOutDto> UpdateAsync(int id, DeviceTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.DeviceTypeName, 100, nameof(dto.DeviceTypeName));

            AppLogger.Info($"DeviceTypeService.UpdateAsync | Id={id} Name={dto.DeviceTypeName} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("DeviceType not found.");
            var old = new { entity.DeviceTypeId, entity.DeviceTypeName, entity.IsActive };

            entity.DeviceTypeName = dto.DeviceTypeName;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("DeviceTypeMaster", entity.DeviceTypeId.ToString(), old, entity, $"[UPDATE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new DeviceTypeOutDto(entity.DeviceTypeId, entity.DeviceTypeCode, entity.DeviceTypeName, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"DeviceTypeService.ActivateAsync | Id={id} Active={active} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("DeviceType not found.");
            var old = new { entity.DeviceTypeId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("DeviceTypeMaster", entity.DeviceTypeId.ToString(), old, new { entity.DeviceTypeId, entity.IsActive }, $"[ACTIVATE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Warn($"DeviceTypeService.DeleteAsync | Id={id} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("DeviceType not found.");
            if (!entity.IsActive) return;

            var old = new { entity.DeviceTypeId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.DeleteAsync(entity, ct);

            await _audit.AddAsync("DeviceTypeMaster", entity.DeviceTypeId.ToString(), old, new { entity.DeviceTypeId, entity.IsActive }, $"[DELETE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
