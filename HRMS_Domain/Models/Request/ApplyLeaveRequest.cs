namespace HRMS_Domain.Models.Request
{
    public class ApplyLeaveRequest
    {
        public int EmpId { get; set; }

        public int LeaveTypeId { get; set; }

        public DateOnly FromDate { get; set; }

        public int FromLeaveDayPart { get; set; }

        public DateOnly ToDate { get; set; }

        public int? ToLeaveDayPart { get; set; }

        public decimal NumberOfDays { get; set; }

        public string LeaveReason { get; set; } = null!;

        public string? LeaveDetail { get; set; }
    }
}
