namespace HRMS_Domain.Models.DTOs.Reimbursement
{
    public class MobileBillReimbursementDto
    {
        public DateOnly BillDate { get; set; }
        public string BillNo { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateOnly BillPeriod { get; set; } 
        public decimal Amount { get; set; }
        public string DocumentUrl { get; set; } = string.Empty;
        public string? Status { get; set; }
    }
}
