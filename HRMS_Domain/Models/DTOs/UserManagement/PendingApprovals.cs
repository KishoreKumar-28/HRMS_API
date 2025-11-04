using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserManagement
{
    public class PendingApprovalDto
    {
        public int RecordId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int ApproveChecklistId { get; set; }
        public int ChecklistId { get; set; }
        public string ChecklistName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
    }
}
