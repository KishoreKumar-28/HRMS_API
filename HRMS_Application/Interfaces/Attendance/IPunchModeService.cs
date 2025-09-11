using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IPunchModeService
    {
        Task<IReadOnlyList<PunchModeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);
        Task<PunchModeOutDto?> GetAsync(int id, CancellationToken ct = default);
        Task<PunchModeOutDto> CreateAsync(PunchModeCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default);
        Task<PunchModeOutDto> UpdateAsync(int id, PunchModeUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default);
        Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default);
    }
}
