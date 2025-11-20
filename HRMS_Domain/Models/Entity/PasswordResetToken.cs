using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class PasswordResetToken
{
    public long Id { get; set; }

    public int UserId { get; set; }

    public string Token { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }

    public bool IsUsed { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid CompanyId { get; set; }

    public short? BranchId { get; set; }
    public DateTime? LastRequestedAt { get; set; }
    public int AttemptCount { get; set; } = 1;

    public DateTime? LastRequestedAt { get; set; }

    public int AttemptCount { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
