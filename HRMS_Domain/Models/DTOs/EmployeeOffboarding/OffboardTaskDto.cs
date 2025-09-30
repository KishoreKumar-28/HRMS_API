namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class OffboardTaskDto
    {
        public long TaskId { get; set; }

        public long OffboardId { get; set; }

        public string TaskType { get; set; } = null!;

        public string? Description { get; set; }

        public int AssignedBy { get; set; }

        public int AssignedTo { get; set; }

        public DateTime DueDate { get; set; }

        public bool? IsCompleted { get; set; }

        public DateTime? CompletedAt { get; set; }

        public string? Remarks { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }
    }
}
