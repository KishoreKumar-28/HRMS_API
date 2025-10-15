using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Masters
{
    public class EmployeePrefixDto
    {
    }
    public class EmployeePrefixInDto
    {
        public int PrefixId { get; set; }
        [Required]
        [StringLength(6, ErrorMessage = "Prefix cannot exceed 6 characters.")]
        public string Prefix { get; set; } = null!;

        [Required]
        public Guid CompanyId { get; set; }

        [Required]
        public short EmpTypeId { get; set; }

        public bool? IsActive { get; set; } = true;

        public string? ReasonToEdit { get; set; }
    }
    
    public class EmployeePrefixLoadDto
    {
        public int PrefixId { get; set; }

        public string Prefix { get; set; } = null!;

        public Guid CompanyId { get; set; }

        public int EmpTypeId { get; set; }
        public string? CompanyName { get; set; }
        public string? EmployeeTypeName { get; set; }
        public int Sequence { get; set; }

        public bool? IsActive { get; set; }

        public string? CreatedByName { get; set; }  // optional: if you join Users table

        public string? EditedByName { get; set; }   // optional: if you join Users table

        public DateTime? CreatedAt { get; set; }

        public DateTime? EditedAt { get; set; }
        public int CreatedBy { get; set; }
        public int EditedBy { get; set; }

        public long? ReasonId { get; set; }
        public string? ReasonName { get; set; }
    }

}
