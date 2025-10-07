using HRMS_Domain.Models.DTOs.Companies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Company
{
    public class BranchGetDto
    {
        public short BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool? IsActive { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public string? EditedByName { get; set; }
        public CompanyBranchAddressGetDto? Address { get; set; }
    }
}
