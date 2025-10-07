using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace HRMS_Domain.Models.Entity;

public partial class Branch
{
    public short BranchId { get; set; }

    public string BranchName { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public bool? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AssignShift> AssignShifts { get; set; } = new List<AssignShift>();

    public virtual ICollection<AttendancePolicy> AttendancePolicies { get; set; } = new List<AttendancePolicy>();
    [JsonIgnore]
    public virtual ICollection<BranchAddress> BranchAddresses { get; set; } = new List<BranchAddress>();

    public virtual Company Company { get; set; } = null!;

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<DataReimbursement> DataReimbursements { get; set; } = new List<DataReimbursement>();

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    public virtual ICollection<Holiday> Holidays { get; set; } = new List<Holiday>();

    public virtual ICollection<LocalConveyance> LocalConveyances { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursements { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();

    public virtual ICollection<ReAllocationAllowane> ReAllocationAllowanes { get; set; } = new List<ReAllocationAllowane>();

    public virtual ICollection<ReimbursementApproval> ReimbursementApprovals { get; set; } = new List<ReimbursementApproval>();

    public virtual ICollection<ReimbursementMaster> ReimbursementMasters { get; set; } = new List<ReimbursementMaster>();

    public virtual ICollection<Reimbursement> Reimbursements { get; set; } = new List<Reimbursement>();

    public virtual ICollection<ShiftAllowane> ShiftAllowanes { get; set; } = new List<ShiftAllowane>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
