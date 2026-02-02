using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class EmployeeProbation
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public DateOnly ProbationStartDate { get; set; }

    public DateOnly ProbationEndDate { get; set; }

    public DateOnly? ExtendedTill { get; set; }

    public int HrStatusId { get; set; }

    public int? HrApprovedBy { get; set; }

    public DateTime? HrApprovedOn { get; set; }

    public int ManagerStatusId { get; set; }

    public int? ManagerApprovedBy { get; set; }

    public DateTime? ManagerApprovedOn { get; set; }

    public string? ManagerRemarks { get; set; }

    public bool? IsAutoTriggered { get; set; }

    public DateTime? AutoTriggeredOn { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateOnly? ConfirmationDate { get; set; }

    public int CreatedBy { get; set; }

    public int? UpdatedBy { get; set; }

    public int? ConfirmationStatusId { get; set; }

    public string? HrRemarks { get; set; }

    public virtual Status? ConfirmationStatus { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Status HrStatus { get; set; } = null!;

    public virtual Status ManagerStatus { get; set; } = null!;

    public virtual User? UpdatedByNavigation { get; set; }
}
