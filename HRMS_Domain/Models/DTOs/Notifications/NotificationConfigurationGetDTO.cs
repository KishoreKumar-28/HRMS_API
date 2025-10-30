using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Notifications
{
    public class NotificationConfigurationGetDTO
    {
        public long NotificationConfigId { get; set; }

        public Guid CompanyId { get; set; }

        public int? BranchId { get; set; }

        public string ModuleName { get; set; } = null!;

        public string SubModuleName { get; set; } = null!;

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public string Action { get; set; } = null!;

        public bool IsActive { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public int? EditedBy { get; set; }

        public DateTime? EditedAt { get; set; }
    }
}
