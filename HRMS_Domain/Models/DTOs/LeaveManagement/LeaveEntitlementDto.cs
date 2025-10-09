using HRMS_Domain.Models.Entity;

namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    public class LeaveEntitlementDto
    {
        public long LeaveEntitlementId { get; set; }

        public int EmpId { get; set; }

        public int LeaveTypeId { get; set; }
       
        public string? LeaveTypeName { get; set; } = null;
        
        public int EmpTypeId { get; set; }
        
        public string? EmpTypeName { get; set; } = null;

        public decimal TotalAllocated { get; set; }

        public decimal? MonthAllocation { get; set; }

        public short Year { get; set; }

        public short LastCreditedMonth { get; set; }

        public decimal TotalUsed { get; set; }

        public decimal Balance { get; set; }

        public bool IsExpired { get; set; }

        public DateTime? ExpiresOn { get; set; }

        public bool? IsCarryForwardExpired { get; set; }

        public decimal? CarryForward { get; set; }

        public DateTime? CarryForwardExpiry { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }
    }
}
