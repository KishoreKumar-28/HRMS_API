using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;

namespace HRMS_Domain.Models.Entity;

public partial class AttendanceDevice
{
    public int DeviceId { get; set; }

    public string DeviceName { get; set; } = null!;

    public int DeviceTypeId { get; set; }

    public int? LocationId { get; set; }

    public string? SerialNumber { get; set; }

    public IPAddress? Ipaddress { get; set; }

    public PhysicalAddress? MacAddress { get; set; }

    public int ConnectionTypeId { get; set; }

    public string? ConnectionString { get; set; }

    public string? ApiEndpoint { get; set; }

    public bool IsOnline { get; set; }

    public DateTime? LastSyncTime { get; set; }

    public string? Settings { get; set; }

    public string? DeviceManualUrl { get; set; }

    public List<string>? InstallationDocumentUrls { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public int? EditedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? EditedAt { get; set; }

    public long? ReasonId { get; set; }

    public virtual ConnectionTypeMaster ConnectionType { get; set; } = null!;

    public virtual DeviceTypeMaster DeviceType { get; set; } = null!;

    public virtual AttendanceLocation? Location { get; set; }
}
