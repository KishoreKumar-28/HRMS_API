using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
   
    public class InterviewDto
    {
        public int InterviewId { get; set; }
        public int CandidateScreeningId { get; set; }
        public string InterviewType { get; set; } = null!;
        public string Feedback { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime ScheduledDate { get; set; }
        public int InterviewRound { get; set; }
        public int PrimaryInterviewer { get; set; }
        public int? SecondaryInterviewer { get; set; }
        public bool IsMailToCandidate { get; set; }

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
        public string InterviewType { get; set; } = null!;
        public DateTime ScheduledDate { get; set; }
        public int InterviewRound { get; set; }
        public int PrimaryInterviewer { get; set; }
        public int? SecondaryInterviewer { get; set; }
        public bool IsMailToCandidate { get; set; }
      
        public string? MeetingLink { get; set; }
        
    }

  
    public class InterviewUpdateDto
    {
        public int CandidateScreeningId { get; set; }
        public string InterviewType { get; set; } = null!;
        public DateTime ScheduledDate { get; set; }
        public int InterviewRound { get; set; }
        public int PrimaryInterviewer { get; set; }
        public int? SecondaryInterviewer { get; set; }
        public bool IsMailToCandidate { get; set; }
        public string? MeetingLink { get; set; }
     
         
    }
    public class UpdateInterviewFeedbackDto
    {
        public int InterviewId { get; set; }
        public string Feedback { get; set; } = string.Empty;
        public int StatusId { get; set; }   
    }


    public class InterviewDeleteDto
    {
        public int ReasonId { get; set; }
    }
}
