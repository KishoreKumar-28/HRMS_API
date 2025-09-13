using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Company
{
    public class CompanyGetDto
    {
        public Guid CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public string? EditedByName { get; set; }
    }
}
