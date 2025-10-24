using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class Notification
{
    public int NotificationId { get; set; }

    public int UserId { get; set; }

    public Guid CompanyId { get; set; }

    public short BranchId { get; set; }

    public int? DeviceTypeId { get; set; }

    public string Title { get; set; } = null!;

    public string Message { get; set; } = null!;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? ActionUrlBackup { get; set; }

    public string? Action { get; set; }

    public string? EntityId { get; set; }

    public virtual DeviceTypeMaster? DeviceType { get; set; }
}
