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
    public sealed class RegTypeService : IRegTypeService
    {
        private readonly IRegTypeRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly HRMSDbContext _db;

        public RegTypeService(IRegTypeRepository repo, IAuditRepository audit, HRMSDbContext db)
        {
            _repo = repo;
            _audit = audit;
            _db = db;
        }

        public async Task<IReadOnlyList<RegTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"RegTypeService.ListAsync | IsActive={isActive} Query={q}");
            var list = await _repo.ListAsync(isActive, q, ct);

            return list.Select(e =>
                new RegTypeOutDto(e.RegularizationTypeId, e.RegularizationTypeCode,
                                  e.RegularizationTypeName, e.RequiresManagerApproval, e.IsActive)).ToList();
        }

        public async Task<RegTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Info($"RegTypeService.GetAsync | Id={id}");

            var entity = await _repo.GetAsync(id, ct);
            return entity is null ? null :
                new RegTypeOutDto(entity.RegularizationTypeId, entity.RegularizationTypeCode,
                                  entity.RegularizationTypeName, entity.RequiresManagerApproval, entity.IsActive);
        }

        public async Task<RegTypeOutDto> CreateAsync(RegTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.RegularizationTypeCode, 40, nameof(dto.RegularizationTypeCode));
            Guard.Name(dto.RegularizationTypeName, 100, nameof(dto.RegularizationTypeName));

            AppLogger.Info($"RegTypeService.CreateAsync | Code={dto.RegularizationTypeCode} Name={dto.RegularizationTypeName} User={createdBy}");

            var entity = new RegularizationTypeMaster
            {
                RegularizationTypeCode = dto.RegularizationTypeCode,
                RegularizationTypeName = dto.RegularizationTypeName,
                RequiresManagerApproval = dto.RequiresApproval,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.CreateAsync(entity, ct);

            await _audit.AddAsync("RegularizationTypeMaster", entity.RegularizationTypeId.ToString(),
                null, entity, $"[CREATE] {reasonText.Trim()}", createdBy, ct);
            await tx.CommitAsync(ct);

            return new RegTypeOutDto(entity.RegularizationTypeId, entity.RegularizationTypeCode,
                                     entity.RegularizationTypeName, entity.RequiresManagerApproval, entity.IsActive);
        }

        public async Task<RegTypeOutDto> UpdateAsync(int id, RegTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.RegularizationTypeName, 100, nameof(dto.RegularizationTypeName));

            AppLogger.Info($"RegTypeService.UpdateAsync | Id={id} Name={dto.RegularizationTypeName} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("RegularizationType not found.");
            var old = new { entity.RegularizationTypeId, entity.RegularizationTypeName, entity.RequiresManagerApproval, entity.IsActive };

            entity.RegularizationTypeName = dto.RegularizationTypeName;
            entity.RequiresManagerApproval = dto.RequiresApproval;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            entity = await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("RegularizationTypeMaster", entity.RegularizationTypeId.ToString(),
                old, entity, $"[UPDATE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);

            return new RegTypeOutDto(entity.RegularizationTypeId, entity.RegularizationTypeCode,
                                     entity.RegularizationTypeName, entity.RequiresManagerApproval, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"RegTypeService.ActivateAsync | Id={id} Active={active} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("RegularizationType not found.");
            var old = new { entity.RegularizationTypeId, entity.IsActive };

            entity.IsActive = active;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.UpdateAsync(entity, ct);

            await _audit.AddAsync("RegularizationTypeMaster", entity.RegularizationTypeId.ToString(),
                old, new { entity.RegularizationTypeId, entity.IsActive }, $"[ACTIVATE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Warn($"RegTypeService.DeleteAsync | Id={id} User={editedBy}");

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("RegularizationType not found.");
            if (!entity.IsActive) return;

            var old = new { entity.RegularizationTypeId, entity.IsActive };
            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            await _repo.DeleteAsync(entity, ct);

            await _audit.AddAsync("RegularizationTypeMaster", entity.RegularizationTypeId.ToString(),
                old, new { entity.RegularizationTypeId, entity.IsActive }, $"[DELETE] {reasonText.Trim()}", editedBy, ct);
            await tx.CommitAsync(ct);
        }
    }
}
