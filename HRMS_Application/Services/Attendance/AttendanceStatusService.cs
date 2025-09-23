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
    public sealed class AttendanceStatusService : IAttendanceStatusService
    {
        private readonly IAttendanceStatusRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly HRMSDbContext _db;

        public AttendanceStatusService(IAttendanceStatusRepository repo, IAuditRepository audit, HRMSDbContext db)
        {
            _repo = repo;
            _audit = audit;
            _db = db;
        }

        public async Task<IReadOnlyList<StatusOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"StatusService.ListAsync | IsActive={isActive} Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e =>
                new StatusOutDto(e.StatusId, e.StatusCode, e.StatusName,
                                 e.IsCountedAsPresent, e.IsDeductible, e.IsActive)).ToList();
        }

        public async Task<StatusOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Info($"StatusService.GetAsync | Id={id}");

            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null :
                new StatusOutDto(entity.StatusId, entity.StatusCode, entity.StatusName,
                                 entity.IsCountedAsPresent, entity.IsDeductible, entity.IsActive);
        }

        public async Task<StatusOutDto> CreateAsync(StatusCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.StatusCode, 30, nameof(dto.StatusCode));
            Guard.Name(dto.StatusName, 100, nameof(dto.StatusName));

            AppLogger.Info($"StatusService.CreateAsync | Code={dto.StatusCode} Name={dto.StatusName} User={createdBy}");

            var entity = new AttendanceStatusMaster
            {
                StatusCode = dto.StatusCode,
                StatusName = dto.StatusName,
                IsCountedAsPresent = dto.IsCountedAsPresent,
                IsDeductible = dto.IsDeductible,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.CreateAsync(entity, ct);

            await _audit.AddAsync("AttendanceStatusMaster", entity.StatusId.ToString(),
                null, entity, $"[CREATE] {reasonText.Trim()}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new StatusOutDto(entity.StatusId, entity.StatusCode, entity.StatusName,
                                    entity.IsCountedAsPresent, entity.IsDeductible, entity.IsActive);
        }

        public async Task<StatusOutDto> UpdateAsync(int id, StatusUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.StatusName, 100, nameof(dto.StatusName));

            AppLogger.Info($"StatusService.UpdateAsync | Id={id} Name={dto.StatusName} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Status not found.");
            var old = new { entity.StatusId, entity.StatusName, entity.IsCountedAsPresent, entity.IsDeductible, entity.IsActive };

            entity.StatusName = dto.StatusName;
            entity.IsCountedAsPresent = dto.IsCountedAsPresent;
            entity.IsDeductible = dto.IsDeductible;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("AttendanceStatusMaster", entity.StatusId.ToString(),
                old, entity, $"[UPDATE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new StatusOutDto(entity.StatusId, entity.StatusCode, entity.StatusName,
                                    entity.IsCountedAsPresent, entity.IsDeductible, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"StatusService.ActivateAsync | Id={id} Active={active} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Status not found.");
            var old = new { entity.StatusId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("AttendanceStatusMaster", entity.StatusId.ToString(),
                old, new { entity.StatusId, entity.IsActive }, $"[ACTIVATE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Warn($"StatusService.DeleteAsync | Id={id} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Status not found.");
            if (!entity.IsActive) return;

            var old = new { entity.StatusId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.DeleteAsync(entity, ct);

            await _audit.AddAsync("AttendanceStatusMaster", entity.StatusId.ToString(),
                old, new { entity.StatusId, entity.IsActive }, $"[DELETE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
