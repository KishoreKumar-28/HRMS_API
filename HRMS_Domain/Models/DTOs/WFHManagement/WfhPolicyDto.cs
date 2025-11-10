namespace HRMS_Domain.Models.DTOs.WFHManagement
{
    public class WfhPolicyDto
    {
        public long WfhPolicyId { get; set; }

        public string WfhPolicyName { get; set; } 

        public long GradeId { get; set; }

        public Guid CompanyId { get; set; }

        public short? MaxWfhPerMonth { get; set; }

        public short? MaxWfhPerYear { get; set; }

        public bool RequiresManagerApproval { get; set; }

        public DateOnly EffectiveFrom { get; set; }

        public DateOnly? EffectiveTo { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }
    }
}
