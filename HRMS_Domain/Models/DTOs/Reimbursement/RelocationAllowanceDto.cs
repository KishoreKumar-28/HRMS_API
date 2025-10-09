using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Reimbursement
{
    public class RelocationAllowanceDto
    {
        public int RelocationAllowancesId { get; set; }

        public decimal Amount { get; set; }

        public decimal TotalAmount { get; set; }

        public string BillNo { get; set; }

        public DateOnly BillDate { get; set; }

        public string DocumentUrl { get; set; }

        public string Description { get; set; }

        public string? ApprovalStatus { get; set; }   
        public string? FinanceStatus { get; set; }
    }
}
