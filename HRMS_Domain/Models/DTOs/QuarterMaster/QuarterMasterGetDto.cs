using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.QuarterMaster
{
    public class QuarterMasterGetDto
    {
        public int Qid { get; set; }
        public string Title { get; set; } = null!;

        public string FromMonth { get; set; } = null!;

        public string EndMonth { get; set; } = null!;

        public Guid CompanyId { get; set; }

        public string CompanyName { get; set; } = string.Empty;

        public string CreatedByName { get; set; } = string.Empty;

        public string? EditedByName { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool? IsActive { get; set; }

    }
}
