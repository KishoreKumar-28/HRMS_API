using System;

namespace HRMS_Domain.Models.DTOs.Reimbursement
{
    public class ShiftAllowanceDto
    {
        public int ShiftAllowancesId { get; set; }

        public decimal Amount { get; set; }

        public decimal? TotalAmount { get; set; }

        public string? Period { get; set; }

        public DateOnly? Date { get; set; }

        public string? DocumentUrl { get; set; }

        public string? Description { get; set; }

        public string? ApprovalStatus { get; set; }

        //public string? FinanceStatus { get; set; }
    }
}
