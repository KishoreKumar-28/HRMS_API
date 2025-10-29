using HRMS_Domain.Models.DTOs.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Companies
{
    public class CompanyBranchGetDto
    {
        public Guid CompanyId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public string? CreatedByName { get; set; }
        public string? EditedByName { get; set; }

        public List<BranchsGetDto>? Branches { get; set; }
    }

    public class BranchsGetDto
    {
        public short BranchId { get; set; }
        public string BranchName { get; set; } = string.Empty;
    }
}
