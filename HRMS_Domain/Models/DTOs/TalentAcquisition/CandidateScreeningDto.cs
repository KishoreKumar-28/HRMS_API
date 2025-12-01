using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
    public class CandidateScreeningInDto
    {
        public int? CandidateId { get; set; }
        public int Mrfid { get; set; }
       
        public string NoticePeriod { get; set; } = null!;
        public short DepartmentId { get; set; }

        public string ResumeName { get; set; } = null!;
        public string ResumeUrl { get; set; } = null!;
        public string? ReasonToEdit { get; set; } = null!;

        public string CandidateName { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public DateOnly Dob { get; set; }
        public string EmailId { get; set; } = null!;
        public string ContactNumber { get; set; } = null!;
        public string HighestQualification { get; set; } = null!;
        public DateOnly? EducationStartDate { get; set; }
        public DateOnly? EducationEndDate { get; set; }
        public decimal? Percentage { get; set; }
        public string Specialization { get; set; } = null!;
        public string Institution { get; set; } = null!;
       
        public string CurrentCtc { get; set; }
        public string ExpectedCtc { get; set; }
        public string Location { get; set; } = null!;

        public string Hrremark { get; set; } = null!;
        public string EmployeeSource { get; set; } = null!;
        public int? ReferralEmployeeId { get; set; }
        public short? CityId { get; set; }
        public short? StateId { get; set; }
        public short? CountryId { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? AddressLine3 { get; set; }
        public string? AlternateContactNumber { get; set; }
        public string? EmergencyContactPersonName { get; set; }
        public string? EmergencyContactNumber { get; set; }
        public string? Domicile { get; set; }
        public string? PlaceOfBirth { get; set; }
        public string? Religion { get; set; }
        public string? Nationality { get; set; }

    }
    public class CandidateScreeningDto
    {
        public int CandidateId { get; set; }
        public int TempUserId { get; set; }
        public int Mrfid { get; set; }
        public short? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int EmpTypeId { get; set; }
        public string EmpTypeName { get; set; }
        public string CandidateName { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string ResumeName { get; set; } = null!;
        public string ResumeUrl { get; set; } = null!;
        public DateOnly Dob { get; set; }
        public string EmailId { get; set; } = null!;
        public string ContactNumber { get; set; } = null!;
        public string HighestQualification { get; set; } = null!;
        public string Specialization { get; set; } = null!;
        public string Institution { get; set; } = null!;
       
        public DateOnly? EducationStartDate { get; set; }
        public DateOnly? EducationEndDate { get; set; }
        public decimal? Percentage { get; set; }
        public string CurrentCtc { get; set; } = null!;
        public string ExpectedCtc { get; set; } = null!;
       
        public string NoticePeriod { get; set; } = null!;
        public string Location { get; set; } = null!;
        public int? OverallStatusId { get; set; }
        public string OverallStatusName { get; set; }=null!;
        public string Hrremark { get; set; } = null!;
        public string EmployeeSource { get; set; } = null!;
        public int? ReferralEmployeeId { get; set; }
        public int? StatusId { get; set; }
        public string Status { get; set; }
        public string? Reason { get; set; }
        // Status from Approval service

        public string? PreJoiningDocumentsStatus { get; set; }
        public string? PostJoiningDocumentsStatus { get; set; }
        public string? PreApprovalStatus { get; set; }
        public string? PreOfferStatus { get; set; }
        public string? PostJoiningApprovalStatus { get; set; }
        public string? PreOfferUpdateStatus { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? EditedAt { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public bool IsActive { get; set; }
        public bool? IsAddCandidate { get; set; }
        public short? CityId { get; set; }
        public string City { get; set; } = string.Empty;
        public short? StateId { get; set; }
        public string State { get; set; } = string.Empty;
        public short? CountryId { get; set; }
        public string Country { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string AddressLine3 { get; set; } = string.Empty;
        public string AlternateContactNumber { get; set; } = string.Empty;
        public string EmergencyContactPersonName { get; set; } = string.Empty;
        public string EmergencyContactNumber { get; set; } = string.Empty;
        public string Domicile { get; set; } = string.Empty;
        public string PlaceOfBirth { get; set; } = string.Empty;
        public string Religion { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public bool? IsOfferReleased { get; set; }
        public string ReportingManagerName { get; set; } = string.Empty;
        public int? ReportingManagerId { get; set; }
        public ICollection<InterviewDto> Interviews { get; set; } = new List<InterviewDto>();
        public IList<CandidateExperienceDto> Experiences { get; set; } = new List<CandidateExperienceDto>();
     
    }
    public class CandidateScreeningDtos
    {
        public int CandidateId { get; set; }
        public int Mrfid { get; set; }
      

        public string ResumeName { get; set; } = null!;
        public string ResumeUrl { get; set; } = null!;
        public short? DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string CandidateName { get; set; } = null!;
        public string Gender { get; set; } = null!;
       
        public DateOnly Dob { get; set; }
        public string EmailId { get; set; } = null!;
        public string ContactNumber { get; set; } = null!;
        public string HighestQualification { get; set; } = null!;
        public DateOnly? EducationStartDate { get; set; }
        public DateOnly? EducationEndDate { get; set; }
        public decimal? Percentage { get; set; }
        public string Specialization { get; set; } = null!;
        public string Institution { get; set; } = null!;
       
        public string CurrentCtc { get; set; } = null!;
        public string ExpectedCtc { get; set; } = null!;
       
        public string NoticePeriod { get; set; } = null!;
        public int? StatusId { get; set; }
        public string Location { get; set; } = null!;

        public string Hrremark { get; set; } = null!;
        public string EmployeeSource { get; set; } = null!;
        public int? ReferralEmployeeId { get; set; }
        public int? OverallStatusId { get; set; }
        public string OverallStatusName { get; set; } = null!;

        // Audit fields
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? EditedAt { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public bool IsActive { get; set; }
        public bool? IsAddCandidate { get; set; }
        public string status { get; set; }
        public string? Reason { get; set; }

        public short? CityId { get; set; }
        public string City { get; set; } = string.Empty;
        public short? StateId { get; set; }
        public string State { get; set; } = string.Empty;
        public short? CountryId { get; set; }
        public string Country { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string AddressLine3 { get; set; } = string.Empty;
        public string AlternateContactNumber { get; set; } = string.Empty;
        public string EmergencyContactPersonName { get; set; } = string.Empty;
        public string EmergencyContactNumber { get; set; } = string.Empty;
        public string Domicile { get; set; } = string.Empty;
        public string PlaceOfBirth { get; set; } = string.Empty;
        public string Religion { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public bool? IsOfferReleased { get; set; }
        public ICollection<InterviewDto> Interviews { get; set; } = new List<InterviewDto>();
        public IList<CandidateExperienceDto> Experiences { get; set; } = new List<CandidateExperienceDto>();
        


    }
    public class CandidateApprovalRequest
    {
        public int CandidateId { get; set; }
        public int StatusId { get; set; }
        public string? Reason { get; set; }

    }
    public class CandidateWholeApprovalRequest
    {
        public int CandidateId { get; set; }
        public bool IsOfferReleased { get; set; }

    }
    public class ApprovalResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class UpdateCandidateOverallStatusRequest
    {
        public int CandidateId { get; set; }
        public int OverallStatusId { get; set; }
        public string? Reason { get; set; } = string.Empty;
    }
}
    



