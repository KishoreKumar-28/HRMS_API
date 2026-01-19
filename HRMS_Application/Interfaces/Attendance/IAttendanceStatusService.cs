using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IAttendanceStatusService
    {
        Task<PagedResult<StatusOutDto>> ListAsync(bool? isActive, bool? isHalfDayApplicable, string? q, int page = 1, int pageSize = 12, CancellationToken ct = default);
        Task<StatusOutDto?> GetAsync(int id, CancellationToken ct = default);
        Task<StatusOutDto> CreateAsync(StatusCreateDto dto, int createdBy, string reason, CancellationToken ct = default);
        Task<StatusOutDto> UpdateAsync(int id, StatusUpdateDto dto, int editedBy, string reason, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, string reason, CancellationToken ct = default);
    }
}
