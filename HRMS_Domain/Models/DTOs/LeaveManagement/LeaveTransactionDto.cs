namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    public class LeaveTransactionDto
    {
        public long LeaveTransactionId { get; set; }

        public int EmpId { get; set; }

        public int LeaveTypeId { get; set; }

        public DateOnly FromDate { get; set; }

        public DateOnly ToDate { get; set; }

        public short NumberOfDays { get; set; }

        public string LeaveReason { get; set; } = null!;

        public string? LeaveDetail { get; set; }

        public string LeaveStatus { get; set; } = null!;

        public int? StatusChangedBy { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? ReasonId { get; set; }
    }
}
