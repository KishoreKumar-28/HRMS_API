using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    public class LeavePolicyDto
    {
        public long LeavePolicyId { get; set; }

        public int EmpTypeId { get; set; }

        public int LeaveTypeId { get; set; }

        public short YearlyLeaveLimit { get; set; }

        public bool IsCarryForward { get; set; }

        public short MaxCarryForwardInMonths { get; set; }

        public bool IsMonthlyCredit { get; set; }

        public short MonthlyCredit { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }
    }
}
