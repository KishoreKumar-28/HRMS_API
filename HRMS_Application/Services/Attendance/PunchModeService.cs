using System.Text.RegularExpressions;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class PunchModeService : IPunchModeService
    {
        private readonly IPunchModeRepository _repo;
        public PunchModeService(IPunchModeRepository repo) => _repo = repo;

        private static string GenerateCode(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required for code generation.", nameof(name));
            var clean = Regex.Replace(name.Trim(), @"\s+", "_");
            return clean.ToUpperInvariant();
        }

        public async Task<PagedResult<PunchModeOutDto>> ListAsync(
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
                .Select(e => new PunchModeOutDto(e.PunchModeId, e.PunchModeCode, e.PunchModeName, e.IsActive))
                .ToList();

            return new PagedResult<PunchModeOutDto>(page, pageSize, totalCount, items);
        }
        public async Task<PunchModeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var e = await _repo.GetAsync(id, ct);
            return e is null ? null : new PunchModeOutDto(e.PunchModeId, e.PunchModeCode, e.PunchModeName, e.IsActive);
        }

        public async Task<PunchModeOutDto> CreateAsync(PunchModeCreateDto dto, int createdBy, string reason, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Name(dto.PunchModeName);
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reason);

            var name = dto.PunchModeName.Trim();
            var exists = await _repo.ExistsByNameAsync(name, null, ct);
            Guard.EnsureUnique(exists, "Active record with same Punch Mode already exists.");

            var entity = new PunchModeMaster
            {
                PunchModeName = name,
                PunchModeCode = GenerateCode(name),
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            entity = await _repo.CreateAsync(entity, reason, createdBy, ct);
            return new PunchModeOutDto(entity.PunchModeId, entity.PunchModeCode, entity.PunchModeName, entity.IsActive);
        }

        public async Task<PunchModeOutDto> UpdateAsync(int id, PunchModeUpdateDto dto, int editedBy, string reason, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Name(dto.PunchModeName);
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reason);

            var existing = await _repo.GetAsync(id, ct)
                ?? throw new InvalidOperationException("Record not found.");

            var oldSnapshot = new { existing.PunchModeCode, existing.PunchModeName, existing.IsActive };

            var name = dto.PunchModeName.Trim();
            var exists = await _repo.ExistsByNameAsync(name, id, ct);
            Guard.EnsureUnique(exists, "Active record with same Punch Mode already exists.");

            existing.PunchModeName = name;
            existing.PunchModeCode = GenerateCode(name);
            existing.EditedBy = editedBy;
            existing.EditedAt = DateTime.UtcNow;

            existing = await _repo.UpdateAsync(existing, oldSnapshot, reason, editedBy, ct);
            return new PunchModeOutDto(existing.PunchModeId, existing.PunchModeCode, existing.PunchModeName, existing.IsActive);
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
