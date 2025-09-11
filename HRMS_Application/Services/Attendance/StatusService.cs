using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class StatusService : IStatusService
    {
        private readonly IStatusRepository _repo;
        public StatusService(IStatusRepository repo) => _repo = repo;

        public Task<IReadOnlyList<StatusOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"StatusService.ListAsync called | IsActive={isActive} Query={q}");
            return _repo.ListAsync(isActive, q, ct);
        }

        public Task<StatusOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Info($"StatusService.GetAsync called | Id={id}");
            return _repo.GetAsync(id, ct);
        }

        public Task<StatusOutDto> CreateAsync(StatusCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.StatusCode, 30, nameof(dto.StatusCode));
            Guard.Name(dto.StatusName, 100, nameof(dto.StatusName));

            AppLogger.Info($"StatusService.CreateAsync | Code={dto.StatusCode} Name={dto.StatusName} User={createdBy}");

            return _repo.CreateAsync(dto, createdBy, reasonText.Trim(), ct);
        }

        public Task<StatusOutDto> UpdateAsync(int id, StatusUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.StatusName, 100, nameof(dto.StatusName));

            AppLogger.Info($"StatusService.UpdateAsync | Id={id} Name={dto.StatusName} User={editedBy}");

            return _repo.UpdateAsync(id, dto, editedBy, reasonText.Trim(), ct);
        }

        public Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"StatusService.ActivateAsync | Id={id} Active={active} User={editedBy}");

            return _repo.ActivateAsync(id, active, editedBy, reasonText.Trim(), ct);
        }

        public Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"StatusService.DeleteAsync | Id={id} User={editedBy}");

            return _repo.SoftDeleteAsync(id, editedBy, reasonText.Trim(), ct);
        }
    }
}
