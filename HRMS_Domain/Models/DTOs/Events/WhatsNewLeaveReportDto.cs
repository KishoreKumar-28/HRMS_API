using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Events
{
    public class WhatsNewLeaveReportDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string LeaveTypeName { get; set; }
        public decimal TotalAllocated { get; set; }
        public decimal TotalUsed { get; set; }
        public decimal Available => TotalAllocated - TotalUsed;
    }

    public class WhatsNewUserLeaveReportDto
    {
        public List<WhatsNewLeaveReportDto> LeaveReports { get; set; } = new();
    }
}
