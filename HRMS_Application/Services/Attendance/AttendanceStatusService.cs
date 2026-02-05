using System.Text.RegularExpressions;
using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceStatusService : IAttendanceStatusService
    {
        private readonly IAttendanceStatusRepository _repo;
        public AttendanceStatusService(IAttendanceStatusRepository repo) => _repo = repo;

        private static string GenerateCode(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required for code generation.", nameof(name));

            var clean = System.Text.RegularExpressions.Regex.Replace(name.Trim(), @"\s+", "_");
            return clean.ToUpperInvariant();
        }

        public async Task<PagedResult<StatusOutDto>> ListAsync(
            bool? isActive,
            bool? isHalfDayApplicable,
            string? q,
            int page = 1,
            int pageSize = 12,
            CancellationToken ct = default)
        {
            Guard.Positive(page, nameof(page));
            Guard.Positive(pageSize, nameof(pageSize));

            var (entities, totalCount) = await _repo.ListAsync(isActive, isHalfDayApplicable, q, page, pageSize, ct);

            var items = entities
                .Select(e => new StatusOutDto(e.StatusId, e.StatusCode, e.StatusName, e.IsActive))
                .ToList();

            return new PagedResult<StatusOutDto>(
                page,
                pageSize,
                totalCount,
                items
            );
        }
        public async Task<StatusOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            var e = await _repo.GetAsync(id, ct);
            return e is null ? null : new StatusOutDto(e.StatusId, e.StatusCode, e.StatusName, e.IsActive);
        }

        public async Task<StatusOutDto> CreateAsync(StatusCreateDto dto, int createdBy, string reason, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Name(dto.StatusName);
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reason);

            var name = dto.StatusName.Trim();
            var exists = await _repo.ExistsByNameAsync(name, null, ct);
            Guard.EnsureUnique(exists, "Active record with same Status Name already exists.");

            var entity = new AttendanceStatusMaster
            {
                StatusName = name,
                StatusCode = GenerateCode(name),
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            entity = await _repo.CreateAsync(entity, reason, createdBy, ct);
            return new StatusOutDto(entity.StatusId, entity.StatusCode, entity.StatusName, entity.IsActive);
        }

        public async Task<StatusOutDto> UpdateAsync(int id, StatusUpdateDto dto, int editedBy, string reason, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Name(dto.StatusName);
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reason);

            var existing = await _repo.GetAsync(id, ct)
                ?? throw new InvalidOperationException("Record not found.");

            var oldSnapshot = new { existing.StatusCode, existing.StatusName, existing.IsActive };

            var name = dto.StatusName.Trim();
            var exists = await _repo.ExistsByNameAsync(name, id, ct);
            Guard.EnsureUnique(exists, "Active record with same Status Name already exists.");

            existing.StatusName = name;
            existing.StatusCode = GenerateCode(name);
            existing.EditedBy = editedBy;
            existing.EditedAt = DateTime.UtcNow;

            existing = await _repo.UpdateAsync(existing, oldSnapshot, reason, editedBy, ct);
            return new StatusOutDto(existing.StatusId, existing.StatusCode, existing.StatusName, existing.IsActive);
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
