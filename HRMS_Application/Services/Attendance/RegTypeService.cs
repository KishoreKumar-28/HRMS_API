using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class RegTypeService : IRegTypeService
    {
        private readonly IRegTypeRepository _repo;

        public RegTypeService(IRegTypeRepository repo)
        {
            _repo = repo;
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

            var code = dto.RegularizationTypeCode.Trim().ToUpperInvariant();
            var name = dto.RegularizationTypeName.Trim();

            if (await _repo.ExistsByCodeOrNameAsync(code, name, null, ct))
                throw new InvalidOperationException("Active record with same RegularizationType Code or Name already exists.");

            var entity = new RegularizationTypeMaster
            {
                RegularizationTypeCode = code,
                RegularizationTypeName = name,
                RequiresManagerApproval = dto.RequiresApproval,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.CreateAsync(entity, reasonText, createdBy, ct);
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

            var name = dto.RegularizationTypeName.Trim();

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("RegularizationType not found.");

            if (await _repo.ExistsByCodeOrNameAsync(entity.RegularizationTypeCode, name, id, ct))
                throw new InvalidOperationException("Active record with same RegularizationType Name already exists.");

            var old = new RegularizationTypeMaster
            {
                RegularizationTypeId = entity.RegularizationTypeId,
                RegularizationTypeName = entity.RegularizationTypeName,
                RequiresManagerApproval = entity.RequiresManagerApproval,
                IsActive = entity.IsActive
            };

            entity.RegularizationTypeName = name;
            entity.RequiresManagerApproval = dto.RequiresApproval;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            entity = await _repo.UpdateAsync(old, entity, reasonText, editedBy, ct);
            return new RegTypeOutDto(entity.RegularizationTypeId, entity.RegularizationTypeCode,
                                     entity.RegularizationTypeName, entity.RequiresManagerApproval, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("RegularizationType not found.");
            var old = new RegularizationTypeMaster { RegularizationTypeId = entity.RegularizationTypeId, IsActive = entity.IsActive };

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

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("RegularizationType not found.");
            if (!entity.IsActive) return;

            var old = new RegularizationTypeMaster { RegularizationTypeId = entity.RegularizationTypeId, IsActive = entity.IsActive };

            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(old, entity, reasonText, editedBy, ct);
        }
    }
}
