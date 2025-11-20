using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed record AssignedShiftDto(
       int ShiftId,
       TimeSpan StartTime,
       TimeSpan EndTime,
       bool CrossMidnight
       //decimal RequiredHours

   );
    public sealed record AssignedShiftTimeOnly(
   int ShiftId,
   TimeOnly StartTime,
   TimeOnly EndTime,
   bool CrossMidnight
   //decimal RequiredHours
);
}
