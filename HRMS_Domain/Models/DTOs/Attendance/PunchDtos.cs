using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record PunchRequestDto(
    int? LocationId = null,
    decimal? Latitude = null,
    decimal? Longitude = null,
    string? IpAddress = null,
    string? Notes = null
    );

    public sealed record PunchOutDto(
        long PunchId,
        int UserId,
        DateTime PunchDateTime,
        string PunchTypeCode,
        string PunchModeCode
    );

    public sealed record DailySummaryDto(
        DateOnly AttendanceDate,
        DateTime? CheckInTime,
        DateTime? CheckOutTime,
        decimal? TotalHours,
        decimal? WorkingHours,
        decimal? BreakHours,
        int AttendanceStatusId
    );

    public sealed record PunchResultDto(
        PunchOutDto Punch,
        DailySummaryDto Summary
    );
}
