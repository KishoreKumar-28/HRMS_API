using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class PunchTypeService : IPunchTypeService
    {
        private readonly IPunchTypeRepository _repo;
        public PunchTypeService(IPunchTypeRepository repo) => _repo = repo;

        public Task<IReadOnlyList<PunchTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"PunchTypeService.ListAsync called | IsActive={isActive} Query={q}");
            return _repo.ListAsync(isActive, q, ct);
        }

        public Task<PunchTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Info($"PunchTypeService.GetAsync called | Id={id}");
            return _repo.GetAsync(id, ct);
        }

        public Task<PunchTypeOutDto> CreateAsync(PunchTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.PunchTypeCode, 20, nameof(dto.PunchTypeCode));
            Guard.Name(dto.PunchTypeName, 100, nameof(dto.PunchTypeName));

            AppLogger.Info($"PunchTypeService.CreateAsync | Code={dto.PunchTypeCode} Name={dto.PunchTypeName} User={createdBy}");

            return _repo.CreateAsync(dto, createdBy, reasonText.Trim(), ct);
        }

        public Task<PunchTypeOutDto> UpdateAsync(int id, PunchTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.PunchTypeName, 100, nameof(dto.PunchTypeName));

            AppLogger.Info($"PunchTypeService.UpdateAsync | Id={id} Name={dto.PunchTypeName} User={editedBy}");

            return _repo.UpdateAsync(id, dto, editedBy, reasonText.Trim(), ct);
        }

        public Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"PunchTypeService.ActivateAsync | Id={id} Active={active} User={editedBy}");

            return _repo.ActivateAsync(id, active, editedBy, reasonText.Trim(), ct);
        }

        public Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"PunchTypeService.DeleteAsync | Id={id} User={editedBy}");

            return _repo.SoftDeleteAsync(id, editedBy, reasonText.Trim(), ct);
        }
    }
}
