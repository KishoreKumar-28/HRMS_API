using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Notifications
{
    public class NotificationConfigurationDTO
    {        
        public Guid CompanyId { get; set; }
        public int? BranchId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public string SubModuleName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;       
    }

    public class NotificationConfigurationUpdateDTO
    {
        public long NotificationConfigId { get; set; }
        public Guid CompanyId { get; set; }
        public int? BranchId { get; set; }     
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
    }
}
