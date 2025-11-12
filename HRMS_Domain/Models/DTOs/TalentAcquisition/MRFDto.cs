using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
    public class MrfMasterInDto
    {
       public Guid? CompanyId { get; set; }
        public short? branchId { get; set; }
        public DateTime ReqDate { get; set; }
        public int RequestedBy { get; set; }
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string? Justification { get; set; }
        public string? MrfNumber { get; set; }
      


        public DateTime? RequiredBy { get; set; }
        public bool IsBudgeted { get; set; }
        public short? TeamId { get; set; }
        public short? DesignationId { get; set; }
        public short? RoleId { get; set; }
        public string? Location { get; set; }
        public int? ReportingManagerId { get; set; }
        public short? EmploymentTypeId { get; set; }
        public string? Currency { get; set; }
        public string? AnnualCtcFrom { get; set; }
        public string? AnnualCtcTo { get; set; }
        public string? PayrollType { get; set; }
        public string? Qualification { get; set; }
        public string? KeyRequirements { get; set; }
        public string? ExperienceFrom { get; set; }
        public string? ExperienceTo { get; set; }
        public string? JobDescription { get; set; }
        public bool IsOpenForEmployeeReferral { get; set; }
        public bool IsOpenForInternalJobPost { get; set; }
        public string? Priority { get; set; }
        public string? HiringType { get; set; }
        public int? ExistingEmployeeId { get; set; }


    }
    public class UpdateMrfMasterInDto
    {
        public int MrfId { get; set; }   
        public DateTime ReqDate { get; set; }
        public int RequestedBy { get; set; }
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string? Justification { get; set; }
      

       

        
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
          public string MrfNumber { get; set; } = null!;
        public string PositionName { get; set; } = null!;
        public int NoOfPositions { get; set; }
        public string? Justification { get; set; }
        public DateTime? RequiredBy { get; set; }
      
        public short? BranchId { get; set; }
        public string? BranchName { get; set; }

        public short? TeamId { get; set; }
        public string? TeamName { get; set; }

        public short? DesignationId { get; set; }
        public string? DesignationName { get; set; }

        public short? RoleId { get; set; }
        public string? RoleName { get; set; }

        public string? Location { get; set; }

        public int? ReportingManagerId { get; set; }
        public string? ReportingManagerName { get; set; }

        public int? EmploymentId { get; set; }
        public string? EmploymentTypeName { get; set; }

        public string? Currency { get; set; }
        public string? AnnualCtcFrom { get; set; }
        public string? AnnualCtcTo { get; set; }
        public string? PayrollType { get; set; }
        public string? Qualification { get; set; }
        public string? KeyRequirements { get; set; }
        public string? ExperienceFrom { get; set; }
        public string? ExperienceTo { get; set; }
        public string? JobDescription { get; set; }
        public bool? IsOpenForEmployeeReferral { get; set; }
        public bool? IsOpenForInternalJobPost { get; set; }
        public string? Priority { get; set; }
        public string? HiringType { get; set; }
        public int? ExistingEmployeeId { get; set; }
        public string? ExistingEmployeeName { get; set; }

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
        public DateTime ReqDate { get; set; }
        public string PositionName { get; set; }
        public int NoOfPositions { get; set; }
        public string Justification { get; set; }
        
      
        public DateTime? RequiredBy { get; set; }
        public bool IsBudgeted { get; set; }

        // ✅ Added Fields
        public short? BranchId { get; set; }
        public string BranchName { get; set; }
        public Guid? CompanyId { get; set; }
        public string CompanyName { get; set; }
        public short? TeamId { get; set; }
        public string TeamName { get; set; }
        public short? DesignationId { get; set; }
        public string DesignationName { get; set; }
        public short? RoleId { get; set; }
        public string RoleName { get; set; }
        public int? EmploymentTypeId { get; set; }
        public string EmploymentTypeName { get; set; }
        public int? ReportingManagerId { get; set; }
        public string ReportingManagerName { get; set; }
        public int? ExistingEmployeeId { get; set; }
        public string ExistingEmployeeName { get; set; }

        public string Location { get; set; }
        public string Currency { get; set; }
        public string AnnualCtcFrom { get; set; }
        public string AnnualCtcTo { get; set; }
        public string PayrollType { get; set; }
        public string Qualification { get; set; }
        public string KeyRequirements { get; set; }
        public string ExperienceFrom { get; set; }
        public string ExperienceTo { get; set; }
        public string JobDescription { get; set; }
        public bool? IsOpenForEmployeeReferral { get; set; }
        public bool? IsOpenForInternalJobPost { get; set; }
        public string Priority { get; set; }
        public string HiringType { get; set; }
        public string? HrManagerReason { get; set; }
        public string? CeoReason { get; set; }
        // Existing
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public string RequestedByName { get; set; }
        public string CreatedByName { get; set; }
        public string EditedByName { get; set; }
        public string HrManagerStatus { get; set; }
        public string CeoStatus { get; set; }
        public List<HrallocationDto> HrAllocations { get; set; }
        public List<CandidateScreeningDto> Candidates { get; set; }
    }


}
