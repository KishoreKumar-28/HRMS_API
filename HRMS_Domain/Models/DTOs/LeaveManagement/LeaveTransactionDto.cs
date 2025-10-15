namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    public class LeaveTransactionDto
    {
        public long LeaveTransactionId { get; set; }

        public int EmpId { get; set; }

        public string? EmployeeName { get; set; } = null;

        public int LeaveTypeId { get; set; }

        public string? LeaveTypeName { get; set; }

        public DateOnly FromDate { get; set; }

        public int FromLeaveDayPart { get; set; }

        public string? FromLeaveDayPartName { get; set; }
        public DateOnly ToDate { get; set; }

        public int? ToLeaveDayPart { get; set; }

        public string? ToLeaveDayPartName { get; set; }
        public decimal NumberOfDays { get; set; }

        public string LeaveReason { get; set; } = null!;

        public string? LeaveDetail { get; set; }

        public int LeaveStatus { get; set; }

        public string? LeaveStatusName { get; set; }

        public int? StatusChangedBy { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }
    }
}
