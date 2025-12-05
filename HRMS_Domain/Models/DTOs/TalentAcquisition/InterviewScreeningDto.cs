using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
    public class CandidateWithInterviewsDto
    {
        public int CandidateId { get; set; }
        public string CandidateName { get; set; }
        public int MrfId { get; set; }
        public string Gender { get; set; }
        public DateOnly? Dob { get; set; }
        public string EmailId { get; set; }
        public string ContactNumber { get; set; }
        public string HighestQualification { get; set; }
        public string Institution { get; set; }
       
        public string CurrentCtc { get; set; } = null!;
        public string ExpectedCtc { get; set; } = null!;
        public string? NoticePeriod { get; set; }
        public decimal? Percentage { get; set; }
        public DateOnly? EducationStartDate { get; set; }

        public DateOnly? EducationEndDate { get; set; }

        public string? ResumeName { get; set; }

        public string? ResumeUrl { get; set; }

      

        public string Specialization { get; set; }
        public string Location { get; set; }
        public string HrRemark { get; set; }
        public string EmployeeSource { get; set; }
        public int? ReferralEmployeeId { get; set; }
        public int? StatusId { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public DateTime? EditedAt { get; set; }
        public int? EditedBy { get; set; }
        public string EditedByName { get; set; }
        public bool IsActive { get; set; }
        public short CityId { get; set; }
        public string City { get; set; } = string.Empty;
        public short StateId { get; set; }
        public string State { get; set; } = string.Empty;
        public short CountryId { get; set; }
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
        public List<InterviewDto> Interviews { get; set; } = new();
        public IList<CandidateExperienceDto> Experiences { get; set; } = new List<CandidateExperienceDto>();

    }
    public class InterviewDto
    {
        public int InterviewId { get; set; }
        public int CandidateScreeningId { get; set; }
        public short InterviewModeId { get; set; }
        public string InterviewModeName { get; set; } = null!;
        public string Feedback { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateOnly ScheduledDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string InterviewRound { get; set; }
        public int PrimaryInterviewerId { get; set; }
        public int? SecondaryInterviewerId { get; set; }
        public string? PrimaryInterviewerName { get; set; }
        public string? SecondaryIterviewerName { get; set; }
        public bool? IsInterviewComplete { get; set; }


        public int? StatusId { get; set; }
        public string? MeetingLink { get; set; }
        public bool IsActive { get; set; }

        // Audit info
        public int CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? EditedBy { get; set; }
        public string? EditedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public CandidateScreeningDto? Candidate { get; set; }
    }

    

    public class InterviewCreateDto
    {
        public int CandidateScreeningId { get; set; }
        public short InterviewModeId { get; set; }
        public DateOnly ScheduledDate { get; set; }
        public string InterviewRound { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public int PrimaryInterviewer { get; set; }
        public int? SecondaryInterviewer { get; set; }
        public string? MeetingLink { get; set; }
        
    }

  
    public class InterviewUpdateDto
    {
        public int InterviewId { get; set; }
        public int CandidateScreeningId { get; set; }
        public short InterviewModeId { get; set; } 
        public DateOnly ScheduledDate { get; set; }
        public string ReasonToEdit { get; set; } = null!;
        public string InterviewRound { get; set; }
        public int PrimaryInterviewer { get; set; }
        public int? SecondaryInterviewer { get; set; }
        public string FromTime { get; set; }

        public string ToTime { get; set; }

        public string? MeetingLink { get; set; }
     
         
    }
    public class UpdateInterviewFeedbackDto
    {
        public int InterviewId { get; set; }
        public string Feedback { get; set; } = string.Empty;
        public int StatusId { get; set; }
   
    }
    public class InterviewModeDto
    {
        public int InterviewModeId { get; set; }
        public string InterviewModeName { get; set; } = string.Empty;
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool IsActive { get; set; }
        public int? ReasonId { get; set; }
    }
    public class PanelMemberDto
    {
        public List<short> PrimaryMembers { get; set; } = new();
        public List<short> SecondaryMembers { get; set; } = new();
        public Guid? CompanyId { get; set; } // Optional: only for SuperAdmin
    }
    public class InterviewDeleteDto
    {
        public int ReasonId { get; set; }
    }
}
