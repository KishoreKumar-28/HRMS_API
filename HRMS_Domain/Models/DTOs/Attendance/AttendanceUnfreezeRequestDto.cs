using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record AttendanceUnfreezeRequestDto
 (
     List<int> UserIds,
     DateOnly FromDate,
     DateOnly ToDate,
     string? Remarks
 );
    public sealed record AttendanceFreezeOutDto
(
    int UserId,
    string UserName,
    DateOnly AttendanceDate,
    bool IsFreezed,
    bool IsManuallyOverridden,
    string? Remarks
);

}
