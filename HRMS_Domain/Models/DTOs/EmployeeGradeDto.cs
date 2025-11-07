namespace HRMS_Domain.Models.DTOs
{
    public class EmployeeGradeDto
    {
        public long GradeId { get; set; }

        public string GradeCode { get; set; } = null!;

        public string GradeName { get; set; } = null!;

        public string? Description { get; set; }

        public Guid? CompanyId { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }
    }
}
