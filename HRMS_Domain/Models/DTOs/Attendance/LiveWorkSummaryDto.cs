using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Attendance
{
    public sealed class LiveWorkSummaryDto
    {
        public DateOnly Date { get; init; }

        public DateTime? FirstIn { get; init; }
        public DateTime? LastOut { get; init; }

        public decimal TotalHours { get; init; }
        public decimal BreakHours { get; init; }
        public decimal WorkingHours { get; init; }

        public bool IsLive { get; init; }// true → using current time
        public bool IsMinimumHoursAttained { get; init; }
    }

}
