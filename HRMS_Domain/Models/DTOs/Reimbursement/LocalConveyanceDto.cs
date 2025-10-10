using System;

namespace HRMS_Domain.Models.DTOs.Reimbursement
{
    public class LocalConveyanceDto
    {
        public int LocalConveyanceId { get; set; }
        public decimal? TotalAmount { get; set; }
        public DateOnly BillDate { get; set; }
        public string BillNo { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateOnly BillPeriod { get; set; }
        public decimal Amount { get; set; }
        public string DocumentUrl { get; set; } = string.Empty;
        public string? ApprovalStatus { get; set; }
        //public string? FinanceStatus { get; set; }
    }
    public class LocalConveyanceQueryParameters
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchBillNo { get; set; }
    }

}
