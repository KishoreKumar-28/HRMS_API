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
        // Masters
        Task<int> GetPunchTypeIdByCodeAsync(string code, CancellationToken ct = default);
        Task<int> GetPunchModeIdByCodeAsync(string code, CancellationToken ct = default);

        // Punches
        Task<AttendancePunches> InsertPunchAsync(AttendancePunches entity, CancellationToken ct = default);
        Task<List<AttendancePunches>> ListDayPunchesAsync(int userId, DateOnly attendanceDate, CancellationToken ct = default);

        // Daily Attendance
        Task<DailyAttendance?> GetDailyAsync(int userId, DateOnly attendanceDate, CancellationToken ct = default);
        Task UpsertDailyAsync(DailyAttendance daily, CancellationToken ct = default);
    }
}
