namespace HRMS_Domain.Models.DTOs.Masters
{
    public class EmployeeBandDto
    {
        public long BandId { get; set; }

        public string BandName { get; set; } = null!;

        public string BandCode { get; set; } = null!;

        public string? Description { get; set; }

        public decimal? MinSalary { get; set; }

        public decimal? MaxSalary { get; set; }

        public Guid? CompanyId { get; set; }

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? AuditId { get; set; }

    }
}
