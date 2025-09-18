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
        Task<IReadOnlyList<AttendancePolicyDto>> ListAsync(Guid companyId, short branchId, bool? isActive, string? q, CancellationToken ct = default);
        Task<AttendancePolicyDto?> GetAsync(int id, CancellationToken ct = default);
        Task<AttendancePolicyDto> CreateAsync(AttendancePolicyCreateDto dto, int createdBy, Guid companyId, short branchId, string reasonText, CancellationToken ct = default);
        Task<AttendancePolicyDto> UpdateAsync(int id, AttendancePolicyUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default); // 👈 new
        Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default);
    }

}
