using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
    public class HrallocationInDto
    {
        public int? AllocationId { get; set; } // Nullable for Create
        public int Mrfid { get; set; }
        public int AllocatedTo { get; set; }
        public string ReasonToEdit { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
    }

    public class HrallocationDto
    {
        public int AllocationId { get; set; }
        public int Mrfid { get; set; }
        public int AllocatedTo { get; set; }
        public bool? IsAssigned { get; set; }
        public string AllocatedToName { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; } = string.Empty;
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool? IsActive { get; set; }
    }
    public class AllocationWithMrfDto
    {
        public int AllocationId { get; set; }
        public int MrfId { get; set; }
        public int AllocatedTo { get; set; }
        public bool? IsAssigned { get; set; }
        public DateTime? CreatedAt { get; set; }
        public bool? IsActive { get; set; }
        public string RequestedByName { get; set; } = string.Empty;
        public string CreatedByName { get; set; } = string.Empty;
        public string EditedByName { get; set; } = string.Empty;
        // From MRF Master
        public DateTime ReqDate { get; set; }
        public string Mrfnumber { get; set; } = string.Empty;
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string? Justification { get; set; }
        public DateTime? RequiredBy { get; set; }
        public bool IsBudgeted { get; set; }
        public int AddedCandidates { get; set; }
        public int RemainingPositions { get; set; }
        public string? Status => RemainingPositions > 0 ? "Need to Add More" : "Completed";
    }

}
