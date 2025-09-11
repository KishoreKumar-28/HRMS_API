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
    public sealed class RegTypeService : IRegTypeService
    {
        private readonly IRegTypeRepository _repo;
        public RegTypeService(IRegTypeRepository repo) => _repo = repo;

        public Task<IReadOnlyList<RegTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
        {
            AppLogger.Info($"RegTypeService.ListAsync called | IsActive={isActive} Query={q}");
            return _repo.ListAsync(isActive, q, ct);
        }

        public Task<RegTypeOutDto?> GetAsync(int id, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            AppLogger.Info($"RegTypeService.GetAsync called | Id={id}");
            return _repo.GetAsync(id, ct);
        }

        public Task<RegTypeOutDto> CreateAsync(RegTypeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.RegularizationTypeCode, 40, nameof(dto.RegularizationTypeCode));
            Guard.Name(dto.RegularizationTypeName, 100, nameof(dto.RegularizationTypeName));

            AppLogger.Info($"RegTypeService.CreateAsync | Code={dto.RegularizationTypeCode} Name={dto.RegularizationTypeName} User={createdBy}");

            return _repo.CreateAsync(dto, createdBy, reasonText.Trim(), ct);
        }

        public Task<RegTypeOutDto> UpdateAsync(int id, RegTypeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.RegularizationTypeName, 100, nameof(dto.RegularizationTypeName));

            AppLogger.Info($"RegTypeService.UpdateAsync | Id={id} Name={dto.RegularizationTypeName} User={editedBy}");

            return _repo.UpdateAsync(id, dto, editedBy, reasonText.Trim(), ct);
        }

        public Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"RegTypeService.ActivateAsync | Id={id} Active={active} User={editedBy}");

            return _repo.ActivateAsync(id, active, editedBy, reasonText.Trim(), ct);
        }

        public Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);

            AppLogger.Info($"RegTypeService.DeleteAsync | Id={id} User={editedBy}");

            return _repo.SoftDeleteAsync(id, editedBy, reasonText.Trim(), ct);
        }
    }
}
