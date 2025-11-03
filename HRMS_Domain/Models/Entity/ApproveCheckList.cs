using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class ApproveCheckList
{
    public short ApproveCheckListId { get; set; }

    public string CheckListName { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public Guid CompanyId { get; set; }

    public int? CheckListId { get; set; }

    public virtual Company Company { get; set; } = null!;
}
