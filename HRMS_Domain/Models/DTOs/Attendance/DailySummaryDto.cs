using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record DailySummaryDto(
     DateOnly AttendanceDate,
     DateTime? CheckInTime,
     DateTime? CheckOutTime,
     decimal? TotalHours,
     decimal? WorkingHours,
     decimal? BreakHours,
     int AttendanceStatusId
 );
}
