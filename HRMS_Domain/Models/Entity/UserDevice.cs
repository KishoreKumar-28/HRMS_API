using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class UserDevice
{
    public int UserDeviceId { get; set; }

    public int UserId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public int DeviceTypeId { get; set; }

    public string FcmToken { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual DeviceTypeMaster DeviceType { get; set; } = null!;
}
