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
    public sealed class PunchModeService : IPunchModeService
    {
        private readonly IPunchModeRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly HRMSDbContext _db;

        public PunchModeService(IPunchModeRepository repo, IAuditRepository audit, HRMSDbContext db)
        {
            _repo = repo;
            _audit = audit;
            _db = db;
        }

        public async Task<IReadOnlyList<PunchModeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchModeService.ListAsync | IsActive={isActive} Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e => new PunchModeOutDto(e.PunchModeId, e.PunchModeCode, e.PunchModeName, e.IsActive)).ToList();
        }

        public async Task<PunchModeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Info($"PunchModeService.GetAsync | Id={id}");

            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null : new PunchModeOutDto(entity.PunchModeId, entity.PunchModeCode, entity.PunchModeName, entity.IsActive);
        }

        public async Task<PunchModeOutDto> CreateAsync(PunchModeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.PunchModeCode, 30, nameof(dto.PunchModeCode));
            Guard.Name(dto.PunchModeName, 100, nameof(dto.PunchModeName));

            AppLogger.Info($"PunchModeService.CreateAsync | Code={dto.PunchModeCode} Name={dto.PunchModeName} User={createdBy}");

            var entity = new PunchModeMaster
            {
                PunchModeCode = dto.PunchModeCode,
                PunchModeName = dto.PunchModeName,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.CreateAsync(entity, ct);

            await _audit.AddAsync("PunchModeMaster", entity.PunchModeId.ToString(), null, entity, $"[CREATE] {reasonText.Trim()}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new PunchModeOutDto(entity.PunchModeId, entity.PunchModeCode, entity.PunchModeName, entity.IsActive);
        }

        public async Task<PunchModeOutDto> UpdateAsync(int id, PunchModeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.PunchModeName, 100, nameof(dto.PunchModeName));

            AppLogger.Info($"PunchModeService.UpdateAsync | Id={id} Name={dto.PunchModeName} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchMode not found.");
            var old = new { entity.PunchModeId, entity.PunchModeName, entity.IsActive };

            entity.PunchModeName = dto.PunchModeName;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("PunchModeMaster", entity.PunchModeId.ToString(), old, entity, $"[UPDATE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new PunchModeOutDto(entity.PunchModeId, entity.PunchModeCode, entity.PunchModeName, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"PunchModeService.ActivateAsync | Id={id} Active={active} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchMode not found.");
            var old = new { entity.PunchModeId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("PunchModeMaster", entity.PunchModeId.ToString(), old, new { entity.PunchModeId, entity.IsActive }, $"[ACTIVATE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Warn($"PunchModeService.DeleteAsync | Id={id} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("PunchMode not found.");
            if (!entity.IsActive) return;

            var old = new { entity.PunchModeId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.DeleteAsync(entity, ct);

            await _audit.AddAsync("PunchModeMaster", entity.PunchModeId.ToString(), old, new { entity.PunchModeId, entity.IsActive }, $"[DELETE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
