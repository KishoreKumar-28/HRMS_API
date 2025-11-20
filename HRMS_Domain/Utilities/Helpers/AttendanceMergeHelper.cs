using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.Attendance
{
    public static class AttendanceMergeHelper
    {
        // Shared deterministic shift window (same logic as prior GetShiftWindow)
        public static (DateTime start, DateTime end) GetShiftWindowStatic(DateOnly d, bool crossMidnight)
        {
            DateTime nowLocal = DateTime.Now;

            DateTime start;
            DateTime end;

            if (crossMidnight)
            {
                if (nowLocal.TimeOfDay < new TimeSpan(12, 0, 0))
                {
                    // yesterday 12 PM → today 12 PM
                    start = d.AddDays(-1).ToDateTime(new TimeOnly(12, 0));
                    end = d.ToDateTime(new TimeOnly(12, 0));
                }
                else
                {
                    // today 12 PM → tomorrow 12 PM
                    start = d.ToDateTime(new TimeOnly(12, 0));
                    end = d.AddDays(1).ToDateTime(new TimeOnly(12, 0));
                }
            }
            else
            {
                // normal day
                start = d.ToDateTime(TimeOnly.MinValue);
                end = d.ToDateTime(new TimeOnly(23, 59, 59));
            }

            // Force UTC because PostgreSQL timestamptz needs it
            start = DateTime.SpecifyKind(start, DateTimeKind.Utc);
            end = DateTime.SpecifyKind(end, DateTimeKind.Utc);

            return (start, end);
        }

        // Merge web + biometric into ordered PunchEvent list.
        public static List<PunchEvent> MergePunchEvents(IEnumerable<AttendancePunch> webPunches, IEnumerable<BiometricPunchDto> bioPunches)
        {
            var list = new List<PunchEvent>();

            if (webPunches != null)
            {
                foreach (var p in webPunches)
                {
                    list.Add(new PunchEvent
                    {
                        Timestamp = ToUtc(p.PunchDateTime),
                        Type = p.PunchType?.PunchTypeCode ?? AttendanceConstants.PTCheckIn,
                        Source = p.PunchMode?.PunchModeCode ?? "WEB"
                    });
                }
            }

            if (bioPunches != null)
            {
                foreach (var b in bioPunches)
                {
                    list.Add(new PunchEvent
                    {
                        Timestamp = ToUtc(b.LogDate),
                        Type = string.Equals(b.Direction, "in", StringComparison.OrdinalIgnoreCase)
                            ? AttendanceConstants.PTCheckIn
                            : AttendanceConstants.PTCheckOut,
                        Source = "BIOMETRIC"
                    });
                }
            }

            // order, and dedupe exact-time+type
            return list
                .OrderBy(x => x.Timestamp)
                .GroupBy(x => new { x.Timestamp, x.Type })
                .Select(g => g.First())
                .ToList();
        }

        private static DateTime ToUtc(DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Utc) return dt;
            if (dt.Kind == DateTimeKind.Unspecified) return DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime();
            return dt.ToUniversalTime();
        }
    }
}
