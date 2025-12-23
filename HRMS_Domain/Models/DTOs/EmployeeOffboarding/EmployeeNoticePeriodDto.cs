namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    public class EmployeeNoticePeriodDto
    {
        public int EmpNoticeId { get; set; }

        public int EmpTypeId { get; set; }

        public int NoticeDays { get; set; }

        public Guid? CompanyId { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }
    }
}
