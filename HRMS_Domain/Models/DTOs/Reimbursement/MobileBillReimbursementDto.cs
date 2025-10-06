namespace HRMS_Domain.Models.DTOs.Reimbursement
{
    public class MobileBillReimbursementDto
    {
        public decimal Amount { get; set; }
        public decimal TotalAmount { get; set; }
        public string? BillNo { get; set; }
        public DateOnly? BillDate { get; set; }
        public DateOnly? BillPeriod { get; set; }
        public string? DocumentUrl { get; set; }
        public string? Description { get; set; }
        public int? StatusId { get; set; }  
    }
}
