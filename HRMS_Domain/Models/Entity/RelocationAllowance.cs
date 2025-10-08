using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class RelocationAllowance
{
    public int RelocationAllowancesId { get; set; }

    public int UserId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public decimal Amount { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? BillNo { get; set; }

    public DateOnly? BillDate { get; set; }

    public string? DocumentUrl { get; set; }

    public string? Description { get; set; }

    public int StatusId { get; set; }

    public int? ReportingHeadStatusId { get; set; }

    public int? HrmanagerStatusId { get; set; }

    public int? FinanceStatusId { get; set; }

    public int? ReportingHeadApprovedBy { get; set; }

    public DateTime? ReportingHeadApprovedAt { get; set; }

    public int? HrmanagerApprovedBy { get; set; }

    public DateTime? HrmanagerApprovedAt { get; set; }

    public int? FinanceApprovedBy { get; set; }

    public DateTime? FinanceApprovedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? EditedAt { get; set; }

    public int? EditedBy { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual User? EditedByNavigation { get; set; }

    public virtual User? FinanceApprovedByNavigation { get; set; }

    public virtual Status? FinanceStatus { get; set; }

    public virtual User? HrmanagerApprovedByNavigation { get; set; }

    public virtual Status? HrmanagerStatus { get; set; }

    public virtual User? ReportingHeadApprovedByNavigation { get; set; }

    public virtual Status? ReportingHeadStatus { get; set; }

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
