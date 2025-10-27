using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed class AttendanceRulesOptions
    {
        public decimal DefaultRequiredHours { get; set; } = 8.0m;  
        public decimal MinHalfDayHours { get; set; } = 4.0m; 
        public int GraceMinutes { get; set; } = 10;  
    }
}
