using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class CompanyIdMap
{
    public short? OldId { get; set; }

    public Guid? NewId { get; set; }
}
