using System;
using System.Collections.Generic;
using System.Net;

namespace HRMS_Domain.Models.Entity;

public partial class AttendancePunches2025
{
    public long PunchId { get; set; }

    public int UserId { get; set; }

    public DateTime PunchDateTime { get; set; }

    public DateOnly PunchDate { get; set; }

    public int PunchTypeId { get; set; }

    public int PunchModeId { get; set; }

    public int? LocationId { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public IPAddress? Ipaddress { get; set; }

    public string? DeviceId { get; set; }

    public int? DeviceTypeId { get; set; }

    public string? UserAgent { get; set; }

    public string? AppVersion { get; set; }

    public string? PhotoUrl { get; set; }

    public string? BiometricDataUrl { get; set; }

    public string? CardNumber { get; set; }

    public bool IsValidPunch { get; set; }

    public List<string>? ValidationErrors { get; set; }

    public bool IsProcessed { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual DeviceTypeMaster? DeviceType { get; set; }

    public virtual PunchModeMaster PunchMode { get; set; } = null!;

    public virtual PunchTypeMaster PunchType { get; set; } = null!;
}
