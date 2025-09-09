using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class RegularizationTypeMaster
{
    public int RegularizationTypeId { get; set; }

    public string RegularizationTypeCode { get; set; } = null!;

    public string RegularizationTypeName { get; set; } = null!;

    public string? Description { get; set; }

    public bool RequiresDocuments { get; set; }

    public short MaxDaysAllowed { get; set; }

    public bool RequiresManagerApproval { get; set; }

    public bool RequiresHrapproval { get; set; }

    public short DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ICollection<AttendanceRegularization> AttendanceRegularizations { get; set; } = new List<AttendanceRegularization>();
}
