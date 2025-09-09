using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Attendance
{
    public interface IAttendancePunchRepository
    {
        Task<int> GetPunchTypeIdByCodeAsync(string code, CancellationToken ct = default);
        Task<int> GetPunchModeIdByCodeAsync(string code, CancellationToken ct = default);

        Task<AttendancePunch> InsertPunchAsync(AttendancePunch entity, CancellationToken ct = default);
        Task<List<AttendancePunch>> ListDayPunchesAsync(int userId, DateOnly attendanceDate, CancellationToken ct = default);

        Task<DailyAttendance?> GetDailyAsync(int userId, DateOnly attendanceDate, CancellationToken ct = default);
        Task UpsertDailyAsync(DailyAttendance daily, CancellationToken ct = default);
    }
}
