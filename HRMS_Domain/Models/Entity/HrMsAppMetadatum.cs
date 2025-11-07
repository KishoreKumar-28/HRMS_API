using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class HrMsAppMetadatum
{
    public int Id { get; set; }

    public decimal Versioncode { get; set; }

    public string Versionname { get; set; } = null!;

    public string Applink { get; set; } = null!;

    public string Os { get; set; } = null!;

    public DateTime? Createdat { get; set; }

    public DateTime? Updatedat { get; set; }
}
