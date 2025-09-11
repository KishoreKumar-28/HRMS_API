namespace HRMS_Domain.Models.DTOs.Masters
{
    public class EmployeeTypeDto
    {
        public short EmpTypeId { get; set; }

        public string EmpTypeName { get; set; } = null!;

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public int? EditedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public long? ReasonId { get; set; }
    }
}
