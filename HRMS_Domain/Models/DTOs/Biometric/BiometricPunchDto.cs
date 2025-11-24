using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Biometric
{
    public class BiometricPunchDto
    {
        public string EmployeeCode { get; set; } = string.Empty;
        public DateTime LogDate { get; set; }
        public string Direction { get; set; } // "in" or "out"
    }
    public sealed class PunchEvent
    {
        public DateTime Timestamp { get; set; }
        public string Type { get; set; } = string.Empty; // CHECK_IN or CHECK_OUT
        public string Source { get; set; } = string.Empty; // Web/Biometric
    }
}
