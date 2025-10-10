using System.Text.RegularExpressions;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class RegTypeService : IRegTypeService
    {
        private readonly IRegTypeRepository _repo;
        public RegTypeService(IRegTypeRepository repo) => _repo = repo;

        private static string GenerateCode(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required for code generation.", nameof(name));
            var clean = Regex.Replace(name.Trim(), @"\s+", "_");
            return clean.ToUpperInvariant();
        }

        public async Task<PagedResult<RegTypeOutDto>> ListAsync(
            bool? isActive,
            string? q,
            int page = 1,
            int pageSize = 12,
            CancellationToken ct = default)
        {
            Guard.Positive(page, nameof(page));
            Guard.Positive(pageSize, nameof(pageSize));

            var (entities, totalCount) = await _repo.ListAsync(isActive, q, page, pageSize, ct);
            var items = entities
                .Select(e => new RegTypeOutDto(e.RegularizationTypeId, e.RegularizationTypeCode, e.RegularizationTypeName, e.IsActive))
                .ToList();

            return new PagedResult<RegTypeOutDto>(page, pageSize, totalCount, items);
        }
        public async Task<RegTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var e = await _repo.GetAsync(id, ct);
            return e is null ? null : new RegTypeOutDto(e.RegularizationTypeId, e.RegularizationTypeCode, e.RegularizationTypeName, e.IsActive);
        }

        public async Task<RegTypeOutDto> CreateAsync(RegTypeCreateDto dto, int createdBy, string reason, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Name(dto.RegularizationTypeName);
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reason);

            var name = dto.RegularizationTypeName.Trim();
            var exists = await _repo.ExistsByNameAsync(name, null, ct);
            Guard.EnsureUnique(exists, "Active record with same Regularization Type already exists.");

            var entity = new RegularizationTypeMaster
            {
                RegularizationTypeName = name,
                RegularizationTypeCode = GenerateCode(name),
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            entity = await _repo.CreateAsync(entity, reason, createdBy, ct);
            return new RegTypeOutDto(entity.RegularizationTypeId, entity.RegularizationTypeCode, entity.RegularizationTypeName, entity.IsActive);
        }

        public async Task<RegTypeOutDto> UpdateAsync(int id, RegTypeUpdateDto dto, int editedBy, string reason, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Name(dto.RegularizationTypeName);
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reason);

            var existing = await _repo.GetAsync(id, ct)
                ?? throw new InvalidOperationException("Record not found.");

            var oldSnapshot = new { existing.RegularizationTypeCode, existing.RegularizationTypeName, existing.IsActive };

            var name = dto.RegularizationTypeName.Trim();
            var exists = await _repo.ExistsByNameAsync(name, id, ct);
            Guard.EnsureUnique(exists, "Active record with same Regularization Type already exists.");

            existing.RegularizationTypeName = name;
            existing.RegularizationTypeCode = GenerateCode(name);
            existing.EditedBy = editedBy;
            existing.EditedAt = DateTime.UtcNow;

            existing = await _repo.UpdateAsync(existing, oldSnapshot, reason, editedBy, ct);
            return new RegTypeOutDto(existing.RegularizationTypeId, existing.RegularizationTypeCode, existing.RegularizationTypeName, existing.IsActive);
        }

        public Task ActivateAsync(int id, bool active, int editedBy, string reason, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reason);
            return _repo.ActivateAsync(id, active, reason, editedBy, ct);
        }

    }
}
