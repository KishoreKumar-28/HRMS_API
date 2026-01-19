using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record AttendanceFreezeRequestDto
 (
     List<int> UserIds,
     DateOnly FromDate,
     DateOnly ToDate,
     string? Remarks
 );
}
