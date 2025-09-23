using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Reimbursement
{
    public class ReimbursementDto
    {
        public int EmployeeId { get; set; }
        public Guid CompanyId { get; set; }
        public short BranchId { get; set; }
        public short RoleId { get; set; }
        public int ReimbursementId { get; set; }   
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public string BillNo { get; set; } = null!;
        public DateOnly BillDate { get; set; }
        public string? BillPeriod { get; set; }
        public string? DocumentUpload { get; set; }
    }
}
