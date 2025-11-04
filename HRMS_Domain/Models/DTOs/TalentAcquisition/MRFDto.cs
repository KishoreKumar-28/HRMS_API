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
        public string? Mrfnumber { get; set; }
        public string? Experience { get; set; }

        public string? Function { get; set; }

        public decimal? AnnualCtc { get; set; }
        public DateTime? RequiredBy { get; set; }
        public bool IsBudgeted { get; set; }
       
        
    }
    public class UpdateMrfMasterInDto
    {
        public int MrfId { get; set; }   
        public DateTime ReqDate { get; set; }
        public int RequestedBy { get; set; }
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string? Justification { get; set; }
        public string? Experience { get; set; }

        public string? Function { get; set; }

        public decimal? AnnualCtc { get; set; }
        public string? ReasonToEdit { get; set; }
        public DateTime? RequiredBy { get; set; }
        public bool IsBudgeted { get; set; }
       
    }
    public class UpdateMrfStatusDto
    {
        public int MrfId { get; set; }
        public int StatusId { get; set; }
        public string? Reason { get; set; } // Nullable reason field
    }


    public class MrfMasterDto
    {
        public int MrfId { get; set; }
        public DateTime ReqDate { get; set; }
        public int RequestedBy { get; set; }
        public string RequestedByName { get; set; } = null!;
          public string Mrfnumber { get; set; } = null!;
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string? Justification { get; set; }
        public DateTime? RequiredBy { get; set; }
        public string? Experience { get; set; }
        public string? Function { get; set; }

        public decimal? AnnualCtc { get; set; }
        public bool IsBudgeted { get; set; }
        public int? ReasonId { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public DateTime? EditedAt { get; set; }
        public int CurrentStatus { get; set; }
        public string? CurrentStatusName { get; set; }
        public bool? IsActive { get; set; }
        public HrallocationDto? Allocation { get; set; }
        public int AddedCandidates { get; set; }
        public int RemainingPositions { get; set; }
    }
    public class MrfGetDto
    {
        public int MrfId { get; set; }
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string RequestedByName { get; set; } = null!;
        public DateTime ReqDate { get; set; }
        public DateTime? RequiredBy { get; set; }
        public bool IsBudgeted { get; set; }
        public string? CurrentStatus { get; set; } 
        public string CreatedByName { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
    }
    public class MrfStatusSummaryDto
    {
        public int MrfId { get; set; }
        public string MrfNumber { get; set; } 
        public string PositionName { get; set; }
        public int NoOfPositions { get; set; }
        public DateTime ReqDate { get; set; }
        public DateTime? RequiredBy { get; set; }
        public string? Experience { get; set; }
        public string Justification { get; set; }
        public string? Function { get; set; }
        public decimal? AnnualCtc { get; set; }   
        public bool IsBudgeted { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public string RequestedByName { get; set; }
        public string CreatedByName { get; set; }
        public string EditedByName { get; set; }

      
        public string HrManagerStatus { get; set; }
        public string CeoStatus { get; set; }
       
        public ICollection<CandidateScreeningDto> Candidates { get; set; } = new List<CandidateScreeningDto>();
        public List<HrallocationDto> HrAllocations { get; set; } = new();
    }

}
