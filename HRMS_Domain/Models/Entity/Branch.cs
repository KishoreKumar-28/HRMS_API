using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Branch
{
    public short BranchId { get; set; }

    public string BranchName { get; set; } = null!;

    public Guid CompanyId { get; set; }

    public bool? IsActive { get; set; }

    public int? CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AssignShift> AssignShifts { get; set; } = new List<AssignShift>();

    public virtual ICollection<AttendancePolicy> AttendancePolicies { get; set; } = new List<AttendancePolicy>();

    public virtual ICollection<BranchAddress> BranchAddresses { get; set; } = new List<BranchAddress>();

    public virtual ICollection<CandidateScreening> CandidateScreenings { get; set; } = new List<CandidateScreening>();

    public virtual ICollection<CertificateReimbursement> CertificateReimbursements { get; set; } = new List<CertificateReimbursement>();

    public virtual ICollection<CompOffMaster> CompOffMasters { get; set; } = new List<CompOffMaster>();

    public virtual Company Company { get; set; } = null!;

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<DataReimbursement> DataReimbursements { get; set; } = new List<DataReimbursement>();

    public virtual User? EditedByNavigation { get; set; }

    public virtual ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();

    public virtual ICollection<Event> Events { get; set; } = new List<Event>();

    public virtual ICollection<Holiday> Holidays { get; set; } = new List<Holiday>();

    public virtual ICollection<Hrallocation> Hrallocations { get; set; } = new List<Hrallocation>();

    public virtual ICollection<Interview> Interviews { get; set; } = new List<Interview>();

    public virtual ICollection<LocalConveyance> LocalConveyances { get; set; } = new List<LocalConveyance>();

    public virtual ICollection<MobileBillReimbursement> MobileBillReimbursements { get; set; } = new List<MobileBillReimbursement>();

    public virtual ICollection<Mrfmaster> Mrfmasters { get; set; } = new List<Mrfmaster>();

    public virtual ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();

    public virtual ICollection<ReimbursementApproval> ReimbursementApprovals { get; set; } = new List<ReimbursementApproval>();

    public virtual ICollection<ReimbursementMaster> ReimbursementMasters { get; set; } = new List<ReimbursementMaster>();

    public virtual ICollection<Reimbursement> Reimbursements { get; set; } = new List<Reimbursement>();

    public virtual ICollection<RelocationAllowance> RelocationAllowances { get; set; } = new List<RelocationAllowance>();

    public virtual ICollection<ShiftAllowance> ShiftAllowances { get; set; } = new List<ShiftAllowance>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
