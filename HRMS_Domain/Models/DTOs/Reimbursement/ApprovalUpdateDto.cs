using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Reimbursement
{
    public class ApprovalUpdateDto
    {
        public int ReimbursementApprovalId { get; set; }
        public int ReimbursementId { get; set; }
        public int EmployeeId { get; set; }
        public string Status { get; set; } = null!;
        public string? Comments { get; set; }
        public int? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid CompanyId { get; set; }      
        public short BranchId { get; set; }
        public short RoleId { get; set; }
        public int Employee { get; set; }
        public int CreatedBy { get; set; }
    }
}
