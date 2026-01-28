using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeOffboard
{
    public long OffboardId { get; set; }

    public int EmpId { get; set; }

    public Guid? CompanyId { get; set; }

    public DateOnly ResignationDate { get; set; }

    public int ExitTypeId { get; set; }

    public int ExitReasonId { get; set; }

    public string? EmployeeRemarks { get; set; }

    public string PersonalEmail { get; set; } = null!;

    public long PersonalNumber { get; set; }

    public DateOnly? RequestedEndDate { get; set; }

    public int NoticeDays { get; set; }

    public DateOnly EmploymentEndDate { get; set; }

    public int? EmploymentEndDateChangedBy { get; set; }

    public bool? IsNoticeWaived { get; set; }

    public int? IsNoticeWaivedChangedBy { get; set; }

    public string OffboardingStatus { get; set; } = null!;

    public string? RelievingLetterUrl { get; set; }

    public DateTime? RelievingLetterSentAt { get; set; }

    public int? RelievingLetterSentBy { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual User Emp { get; set; } = null!;

    public virtual ICollection<EmployeeOffboardStateHistory> EmployeeOffboardStateHistories { get; set; } = new List<EmployeeOffboardStateHistory>();

    public virtual ICollection<EmployeeOffboardingClearance> EmployeeOffboardingClearances { get; set; } = new List<EmployeeOffboardingClearance>();

    public virtual ICollection<ExitInterviewResponse> ExitInterviewResponses { get; set; } = new List<ExitInterviewResponse>();

    public virtual OffboardExitReason ExitReason { get; set; } = null!;

    public virtual OffboardExitType ExitType { get; set; } = null!;
}
