using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
    public class MrfUserDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
    }
    public class MrfPrefixInDto
    {
        public int PrefixId { get; set; }
        public string Prefix { get; set; } = string.Empty;
        public Guid CompanyId { get; set; }
        public bool? IsActive { get; set; }
        public string? ReasonToEdit { get; set; }
    }

    public class MrfPrefixLoadDto
    {
        public int PrefixId { get; set; }
        public string Prefix { get; set; } = string.Empty;
        public Guid CompanyId { get; set; }
        public int? Sequence { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
    }
}
