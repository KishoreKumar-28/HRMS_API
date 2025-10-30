using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Email
{
    public sealed class EmailConfigurationDto
    {
        public long? EmailConfigId { get; set; }
        public Guid CompanyId { get; set; }
        public short? BranchId { get; set; }
        public string ModuleName { get; set; } = default!;
        public string? SubModuleName { get; set; }
        public string Subject { get; set; } = default!;
        public string FromAddress { get; set; } = default!;
        public string? ToAddress { get; set; }
        public string? CcAddress { get; set; }
        public string? BccAddress { get; set; }
        public string Body { get; set; } = default!;
        public bool IsActive { get; set; } = true;
    }
}
