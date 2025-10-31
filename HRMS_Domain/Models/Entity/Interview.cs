using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Interview
{
    public int InterviewId { get; set; }

    public int CandidateScreeningId { get; set; }

    public string InterviewRound { get; set; } = null!;

    public DateOnly ScheduledDate { get; set; }

    public int PrimaryInterviewer { get; set; }

    public int? SecondaryInterviewer { get; set; }

    public string? Feedback { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public long? ReasonId { get; set; }

    public string? MeetingLink { get; set; }

    public int? FeedbackBy { get; set; }

    public int? StatusId { get; set; }

    public Guid? CompanyId { get; set; }

    public short? BranchId { get; set; }

    public short InterviewModeId { get; set; }

    public string? FromTime { get; set; }

    public string? ToTime { get; set; }

    public bool? IsInterviewComplete { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual CandidateScreening CandidateScreening { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual User? FeedbackByNavigation { get; set; }

    public virtual InterviewMode InterviewMode { get; set; } = null!;

    public virtual User PrimaryInterviewerNavigation { get; set; } = null!;

    public virtual User? SecondaryInterviewerNavigation { get; set; }

    public virtual Status? Status { get; set; }
}
