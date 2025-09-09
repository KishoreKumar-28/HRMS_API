using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceRegularization
{
    public int RegularizationId { get; set; }

    public int UserId { get; set; }

    public DateOnly AttendanceDate { get; set; }

    public int RegularizationTypeId { get; set; }

    public DateTime? RequestedCheckIn { get; set; }

    public DateTime? RequestedCheckOut { get; set; }

    public DateTime? ActualCheckIn { get; set; }

    public DateTime? ActualCheckOut { get; set; }

    public string Reason { get; set; } = null!;

    public List<string>? SupportingDocumentUrls { get; set; }

    public string Status { get; set; } = null!;

    public DateTime SubmittedAt { get; set; }

    public int? L1approverUserId { get; set; }

    public DateTime? L1approvedAt { get; set; }

    public string? L1comments { get; set; }

    public string? L1status { get; set; }

    public int? L2approverUserId { get; set; }

    public DateTime? L2approvedAt { get; set; }

    public string? L2comments { get; set; }

    public string? L2status { get; set; }

    public int? ProcessedBy { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual RegularizationTypeMaster RegularizationType { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
