using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IEmployeeAttendancePolicyService
    {
        Task<IReadOnlyList<EmployeeAttendancePolicyDto>> ListAsync(int userId, bool? isActive, CancellationToken ct = default);
        Task<EmployeeAttendancePolicyDto?> GetAsync(int id, CancellationToken ct = default);
        Task<EmployeeAttendancePolicyDto> CreateAsync(EmployeeAttendancePolicyCreateDto dto, int createdBy, string reasonText, CancellationToken ct = default);
        Task<EmployeeAttendancePolicyDto> UpdateAsync(int id, EmployeeAttendancePolicyUpdateDto dto, int editedBy, string reasonText, CancellationToken ct = default);
        Task ActivateAsync(int id, bool active, int editedBy, string reasonText, CancellationToken ct = default); // 👈 new
        Task DeleteAsync(int id, int editedBy, string reasonText, CancellationToken ct = default);
    }

}
