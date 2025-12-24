using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class AuditLog
{
    public long AuditId { get; set; }

    public string? TableName { get; set; }

    public string? RecordId { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string? AuditInfo { get; set; }

    public int? EditBy { get; set; }

    public DateTime EditedAt { get; set; }

    public virtual ICollection<DocumentTypeMaster> DocumentTypeMasters { get; set; } = new List<DocumentTypeMaster>();

    public virtual ICollection<DocumentType> DocumentTypes { get; set; } = new List<DocumentType>();

    public virtual ICollection<EmployeeBand> EmployeeBands { get; set; } = new List<EmployeeBand>();

    public virtual ICollection<EmployeeGrade> EmployeeGrades { get; set; } = new List<EmployeeGrade>();

    public virtual ICollection<EmployeeOffboard> EmployeeOffboards { get; set; } = new List<EmployeeOffboard>();

    public virtual ICollection<EmployeeType> EmployeeTypes { get; set; } = new List<EmployeeType>();

    public virtual ICollection<LeaveEntitlement> LeaveEntitlements { get; set; } = new List<LeaveEntitlement>();

    public virtual ICollection<LeavePolicy> LeavePolicies { get; set; } = new List<LeavePolicy>();

    public virtual ICollection<LeaveTransaction> LeaveTransactions { get; set; } = new List<LeaveTransaction>();

    public virtual ICollection<LeaveType> LeaveTypes { get; set; } = new List<LeaveType>();

    public virtual ICollection<OffboardExitReason> OffboardExitReasons { get; set; } = new List<OffboardExitReason>();

    public virtual ICollection<OffboardExitType> OffboardExitTypes { get; set; } = new List<OffboardExitType>();

    public virtual ICollection<PostofferApproval> PostofferApprovals { get; set; } = new List<PostofferApproval>();

    public virtual ICollection<PostofferEmployeeDocument> PostofferEmployeeDocuments { get; set; } = new List<PostofferEmployeeDocument>();

    public virtual ICollection<PreofferApproval> PreofferApprovals { get; set; } = new List<PreofferApproval>();

    public virtual ICollection<PreofferCompanyDocument> PreofferCompanyDocuments { get; set; } = new List<PreofferCompanyDocument>();

    public virtual ICollection<PreofferEmployeeDocument> PreofferEmployeeDocuments { get; set; } = new List<PreofferEmployeeDocument>();

    public virtual ICollection<WfhBalance> WfhBalances { get; set; } = new List<WfhBalance>();

    public virtual ICollection<WfhPolicy> WfhPolicies { get; set; } = new List<WfhPolicy>();

    public virtual ICollection<WfhTransaction> WfhTransactions { get; set; } = new List<WfhTransaction>();
}
