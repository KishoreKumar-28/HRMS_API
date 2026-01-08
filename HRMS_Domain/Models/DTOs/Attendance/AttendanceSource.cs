using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public enum AttendanceSource
    {
        WebOnly = 1,
        BiometricOnly = 2,
        Hybrid = 3
    }
}
