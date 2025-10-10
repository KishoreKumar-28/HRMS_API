using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IPunchTypeService
    {
        Task<PagedResult<PunchTypeOutDto>> ListAsync(
            bool? isActive,
            string? q,
            int page = 1,
            int pageSize = 12,
            CancellationToken ct = default);
        Task<PunchTypeOutDto?> GetAsync(int id, CancellationToken ct = default);
        Task<PunchTypeOutDto> CreateAsync(PunchTypeCreateDto dto, int createdBy, string reason, CancellationToken ct = default);
        Task<PunchTypeOutDto> UpdateAsync(int id, PunchTypeUpdateDto dto, int editedBy, string reason, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, string reason, CancellationToken ct = default);
    }
}
