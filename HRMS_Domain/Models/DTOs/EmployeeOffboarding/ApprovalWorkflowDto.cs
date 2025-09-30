using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class ApprovalWorkflowDto
    {
        public int ReportingManagerId { get; set; }
        public int HrId { get; set; }
    }
}
