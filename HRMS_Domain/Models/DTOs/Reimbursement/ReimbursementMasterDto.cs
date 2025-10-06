using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Reimbursement
{
    public class ReimbursementMasterDto
    {
        public string ReimbursementName { get; set; } 
        public string? Description { get; set; }
        public decimal MaxPrice { get; set; }
    }
}
