using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
    public class MrfMasterInDto
    {
       
        public DateTime ReqDate { get; set; }
        public int RequestedBy { get; set; }
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string? Justification { get; set; }
        public DateTime? RequiredBy { get; set; }
        public bool IsBudgeted { get; set; }
       
        
    }
    public class UpdateMrfMasterInDto
    {
        public int MrfId { get; set; }   // Null for create, filled for update
        public DateTime ReqDate { get; set; }
        public int RequestedBy { get; set; }
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string? Justification { get; set; }
        public DateTime? RequiredBy { get; set; }
        public bool IsBudgeted { get; set; }
       
    }

    // Output DTO for details
    public class MrfMasterDto
    {
        public int MrfId { get; set; }
        public DateTime ReqDate { get; set; }
        public int RequestedBy { get; set; }
        public string RequestedByName { get; set; } = null!;
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string? Justification { get; set; }
        public DateTime? RequiredBy { get; set; }
        public bool IsBudgeted { get; set; }
        public int? ReasonId { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool? IsActive { get; set; }
    }

    // DTO for listing (grid view with status summary)
    public class MrfGetDto
    {
        public int MrfId { get; set; }
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string RequestedByName { get; set; } = null!;
        public DateTime ReqDate { get; set; }
        public DateTime? RequiredBy { get; set; }
        public bool IsBudgeted { get; set; }
        public string? CurrentStatus { get; set; }  // from WorkflowStatus
        public string CreatedByName { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
    }
}
