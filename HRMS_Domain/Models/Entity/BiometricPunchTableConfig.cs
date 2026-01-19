using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class BiometricPunchTableConfig
{
    public int Id { get; set; }

    public int BiometricConnectionId { get; set; }

    public string TablePattern { get; set; } = null!;

    public string UserColumnName { get; set; } = null!;

    public string DateTimeColumnName { get; set; } = null!;

    public string? DirectionColumnName { get; set; }

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual BiometricConnectionMaster BiometricConnection { get; set; } = null!;
}
