using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class PunchModeService : IPunchModeService
    {
        private readonly IPunchModeRepository _repo;
        public PunchModeService(IPunchModeRepository repo) => _repo = repo;

        public Task<IReadOnlyList<PunchModeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default)
            => _repo.ListAsync(isActive, q, ct);

        public Task<PunchModeOutDto?> GetAsync(int id, CancellationToken ct = default)
        { Guard.Positive(id, nameof(id)); return _repo.GetAsync(id, ct); }

        public Task<PunchModeOutDto> CreateAsync(PunchModeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(createdBy, nameof(createdBy));
            Guard.Reason(reasonText);
            Guard.Code(dto.PunchModeCode, 30, nameof(dto.PunchModeCode));
            Guard.Name(dto.PunchModeName, 100, nameof(dto.PunchModeName));
            return _repo.CreateAsync(dto, createdBy, reasonText.Trim(), ct);
        }

        public Task<PunchModeOutDto> UpdateAsync(int id, PunchModeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            Guard.Name(dto.PunchModeName, 100, nameof(dto.PunchModeName));
            return _repo.UpdateAsync(id, dto, editedBy, reasonText.Trim(), ct);
        }

        public Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            return _repo.ActivateAsync(id, active, editedBy, reasonText.Trim(), ct);
        }

        public Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default)
        {
            Guard.Positive(id, nameof(id));
            Guard.Positive(editedBy, nameof(editedBy));
            Guard.Reason(reasonText);
            return _repo.SoftDeleteAsync(id, editedBy, reasonText.Trim(), ct);
        }
    }
}
