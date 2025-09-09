using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class RegularizationTypeMaster
{
    public int RegularizationTypeId { get; set; }

    public string RegularizationTypeCode { get; set; } = null!;

    public string RegularizationTypeName { get; set; } = null!;

    public bool RequiresApproval { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<AttendanceRegularization> AttendanceRegularizations { get; set; } = new List<AttendanceRegularization>();
}
