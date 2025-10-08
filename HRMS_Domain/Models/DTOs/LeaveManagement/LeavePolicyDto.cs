namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    public class LeavePolicyDto
    {
        public long LeavePolicyId { get; set; }

        public int EmpTypeId { get; set; }

        public int LeaveTypeId { get; set; }

        public decimal YearlyLeaveLimit { get; set; }

        public Guid CompanyId { get; set; }

        public short? BranchId { get; set; }

        public string? Gender { get; set; }

        public string? MaritialStatus { get; set; }

        public bool IsMonthlyCredit { get; set; }

        public decimal? MonthlyCredit { get; set; }

        public string CarryForwardType { get; set; } = null!;

        public short? CarryForwardExpiry { get; set; }

        public string ExpiryType { get; set; } = null!;

        public short? ExpiryPeriod { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }

    }
}
