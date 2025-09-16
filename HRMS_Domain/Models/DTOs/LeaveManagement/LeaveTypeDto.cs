namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    public class LeaveTypeDto
    {
        public int LeaveTypeId { get; set; }

        public string LeaveTypeName { get; set; } = null!;

        public short LeaveLimit { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? ReasonId { get; set; }
    }
}
