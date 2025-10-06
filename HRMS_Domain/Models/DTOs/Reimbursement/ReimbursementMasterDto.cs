using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Reimbursement
{
    public class ReimbursementMasterDto
    {
        public int ReimbursementMasterId { get; set; }
        public string ReimbursementName { get; set; } 
        public string? Description { get; set; }
        public decimal MaxPrice { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedBy { get; set; }
        public string? Status { get; set; }
        public Guid CompanyId { get; set; }
        public short BranchId { get; set; }
    }
}
