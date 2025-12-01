using System;
using System.Collections.Generic;
using System.Net;

namespace HRMS_Domain.Models.Entity;

public partial class AuthToken
{
    public long Id { get; set; }

    public int? UserId { get; set; }

    public string TokenHash { get; set; } = null!;

    public DateTime? IssuedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public string? ReplacedByHash { get; set; }

    public IPAddress? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public string? DeviceId { get; set; }

    public int? TempUserId { get; set; }

    public virtual TempUser? TempUser { get; set; }

    public virtual User? User { get; set; }
}
