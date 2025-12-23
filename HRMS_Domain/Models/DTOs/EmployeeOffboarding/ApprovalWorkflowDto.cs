using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for creating an offboarding approval workflow.
    /// </summary>
    public class ApprovalWorkflowDto
    {
        /// <summary>
        /// Gets or sets the identifier of the reporting manager who will approve the offboarding.
        /// </summary>
        public int ReportingManagerId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the HR representative who will approve the offboarding.
        /// </summary>
        public int HrId { get; set; }
    }
}
