using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class CheckList
{
    public int CheckListId { get; set; }

    public string CheckListName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public long? AuditId { get; set; }

    public virtual ICollection<ApproveCheckList> ApproveCheckLists { get; set; } = new List<ApproveCheckList>();
}
