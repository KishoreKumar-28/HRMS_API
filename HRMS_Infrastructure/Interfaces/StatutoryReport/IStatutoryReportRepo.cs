using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.StatutoryReport
{
    public interface IStatutoryReportRepo
    {
        Task<User?> GetUserDetailsAsync(int userId, CancellationToken ct);
        Task<List<VwCaptureAttendance>> GetCaptureAttendanceAsync(
       Guid companyId,
       short branchId,
       DateOnly from,
       DateOnly to,
       int? departmentId,
       int? divisionId,
       int? designationId,
       List<int>? employeeIds,
       string? attendanceStatus,
       string? regularizationStatus,
       int? leaveStatus,
       string? searchText,
       CancellationToken ct);
        Task<IReadOnlyList<AttendanceStatusMaster>> GetAttendanceStatusMastersAsync(
          CancellationToken ct);
    }
}
