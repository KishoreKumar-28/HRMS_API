using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeOffboard
{
    public long OffboardId { get; set; }

    public int EmpId { get; set; }

    public Guid? CompanyId { get; set; }

    public DateOnly ResignationDate { get; set; }

    public string? ReasonForResignation { get; set; }

    public string? EmployeeRemarks { get; set; }

    public string PersonalEmail { get; set; } = null!;

    public long PersonalNumber { get; set; }

    public DateOnly? RequestedEndDate { get; set; }

    public int NoticeDays { get; set; }

    public DateOnly EmploymentEndDate { get; set; }

    public bool? IsNoticeWaived { get; set; }

    public string? Remarks { get; set; }

    public string? ExitInterviewRemarks { get; set; }

    public string OffboardingStatus { get; set; } = null!;

    public DateTime? RelievingLetterSentAt { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }
}
