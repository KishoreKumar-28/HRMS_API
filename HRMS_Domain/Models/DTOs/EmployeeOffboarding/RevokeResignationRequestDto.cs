using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for withdrawing a resignation request.
    /// </summary>
    public class RevokeResignationRequestDto
    {
        /// <summary>
        /// Gets or sets the employee identifier who is withdrawing the resignation.
        /// </summary>
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the reason for revoking the resignation.
        /// </summary>
        public string? Reason { get; set; }
    }
}
