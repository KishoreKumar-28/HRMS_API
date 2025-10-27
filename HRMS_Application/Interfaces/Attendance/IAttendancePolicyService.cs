using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IAttendancePolicyService
    {
        Task<PagedResult<AttendancePolicyDto>> ListPagedAsync(Guid companyId, short branchId, bool? isActive, string? q, int page, int pageSize, CancellationToken ct);
        Task<AttendancePolicyDto?> GetAsync(int id, CancellationToken ct = default);
        Task<AttendancePolicyDto> CreateAsync(AttendancePolicyCreateDto dto, int createdBy, Guid companyId, short branchId, CancellationToken ct = default);
        Task<AttendancePolicyDto> UpdateAsync(int id, AttendancePolicyUpdateDto dto, int editedBy, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, CancellationToken ct = default);
        Task DeleteAsync(int id, int editedBy, CancellationToken ct = default);
    }

}
