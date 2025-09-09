using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.EmployeeReference
{
    public class EmployeeReferenceGetDto
    {
        public int ReferenceId { get; set; }
        public string ReferrerName { get; set; } = null!;
        public string CompanyCollegeName { get; set; } = null!;
        public string Designation { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string PhoneNo { get; set; } = null!;
        public int StatusId { get; set; }
        public string StatusName { get; set; } = null!;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public string? EditedByName { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}
