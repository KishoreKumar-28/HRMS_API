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
    public sealed class PunchTypeService : IPunchTypeService
    {
        private readonly IPunchTypeRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly HRMSDbContext _db;

        public PunchTypeService(IPunchTypeRepository repo, IAuditRepository audit, HRMSDbContext db)
        {
            _repo = repo;
            _audit = audit;
            _db = db;
        }

        public async Task<IReadOnlyList<PunchTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchTypeService.ListAsync | IsActive={isActive} Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e =>
                new PunchTypeOutDto(e.PunchTypeId, e.PunchTypeCode, e.PunchTypeName, e.IsEntry, e.IsActive)).ToList();
        }

        public async Task<PunchTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Info($"PunchTypeService.GetAsync | Id={id}");

            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null :
                new PunchTypeOutDto(entity.PunchTypeId, entity.PunchTypeCode, entity.PunchTypeName, entity.IsEntry, entity.IsActive);
        }

        public async Task<PunchTypeOutDto> CreateAsync(PunchTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.PunchTypeCode, 20, nameof(dto.PunchTypeCode));
            Guard.Name(dto.PunchTypeName, 100, nameof(dto.PunchTypeName));

            AppLogger.Info($"PunchTypeService.CreateAsync | Code={dto.PunchTypeCode} Name={dto.PunchTypeName} User={createdBy}");

            var entity = new PunchTypeMaster
            {
                PunchTypeCode = dto.PunchTypeCode,
                PunchTypeName = dto.PunchTypeName,
                IsEntry = dto.IsEntry,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.CreateAsync(entity, ct);

            await _audit.AddAsync("PunchTypeMaster", entity.PunchTypeId.ToString(),
                null, entity, $"[CREATE] {reasonText.Trim()}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new PunchTypeOutDto(entity.PunchTypeId, entity.PunchTypeCode, entity.PunchTypeName, entity.IsEntry, entity.IsActive);
        }

        public async Task<PunchTypeOutDto> UpdateAsync(int id, PunchTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.PunchTypeName, 100, nameof(dto.PunchTypeName));

            AppLogger.Info($"PunchTypeService.UpdateAsync | Id={id} Name={dto.PunchTypeName} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchType not found.");
            var old = new { entity.PunchTypeId, entity.PunchTypeName, entity.IsEntry, entity.IsActive };

            entity.PunchTypeName = dto.PunchTypeName;
            entity.IsEntry = dto.IsEntry;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("PunchTypeMaster", entity.PunchTypeId.ToString(), old, entity,
                $"[UPDATE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new PunchTypeOutDto(entity.PunchTypeId, entity.PunchTypeCode, entity.PunchTypeName, entity.IsEntry, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"PunchTypeService.ActivateAsync | Id={id} Active={active} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchType not found.");
            var old = new { entity.PunchTypeId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("PunchTypeMaster", entity.PunchTypeId.ToString(), old,
                new { entity.PunchTypeId, entity.IsActive }, $"[ACTIVATE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Warn($"PunchTypeService.DeleteAsync | Id={id} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchType not found.");
            if (!entity.IsActive) return;

            var old = new { entity.PunchTypeId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.DeleteAsync(entity, ct);

            await _audit.AddAsync("PunchTypeMaster", entity.PunchTypeId.ToString(), old,
                new { entity.PunchTypeId, entity.IsActive }, $"[DELETE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
