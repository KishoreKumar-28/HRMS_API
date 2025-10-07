using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendanceStatusService : IAttendanceStatusService
    {
        private readonly IAttendanceStatusRepository _repo;

        public AttendanceStatusService(IAttendanceStatusRepository repo)
        {
            _repo = repo;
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

            var code = dto.StatusCode.Trim().ToUpperInvariant();
            var name = dto.StatusName.Trim();

            if (await _repo.ExistsByCodeOrNameAsync(code, name, null, ct))
                throw new InvalidOperationException("Active record with same Status Code or Name already exists.");

            var entity = new AttendanceStatusMaster
            {
                StatusCode = code,
                StatusName = name,
                IsCountedAsPresent = dto.IsCountedAsPresent,
                IsDeductible = dto.IsDeductible,
                IsActive = dto.IsActive,
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow
            };

            entity = await _repo.CreateAsync(entity, reasonText, createdBy, ct);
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

            var name = dto.StatusName.Trim();

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Status not found.");

            if (await _repo.ExistsByCodeOrNameAsync(entity.StatusCode, name, id, ct))
                throw new InvalidOperationException("Active record with same Status Name already exists.");

            var old = new AttendanceStatusMaster
            {
                StatusId = entity.StatusId,
                StatusName = entity.StatusName,
                IsCountedAsPresent = entity.IsCountedAsPresent,
                IsDeductible = entity.IsDeductible,
                IsActive = entity.IsActive
            };

            entity.StatusName = name;
            entity.IsCountedAsPresent = dto.IsCountedAsPresent;
            entity.IsDeductible = dto.IsDeductible;
            entity.IsActive = dto.IsActive;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            entity = await _repo.UpdateAsync(old, entity, reasonText, editedBy, ct);
            return new StatusOutDto(entity.StatusId, entity.StatusCode, entity.StatusName,
                                    entity.IsCountedAsPresent, entity.IsDeductible, entity.IsActive);
        }

        public async Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Status not found.");
            var old = new AttendanceStatusMaster { StatusId = entity.StatusId, IsActive = entity.IsActive };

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

            var entity = await _repo.GetAsync(id, ct) ?? throw new InvalidOperationException("Status not found.");
            if (!entity.IsActive) return;

            var old = new AttendanceStatusMaster { StatusId = entity.StatusId, IsActive = entity.IsActive };

            entity.IsActive = false;
            entity.EditedBy = editedBy;
            entity.EditedAt = DateTime.UtcNow;

            await _repo.DeleteAsync(old, entity, reasonText, editedBy, ct);
        }
    }
}
