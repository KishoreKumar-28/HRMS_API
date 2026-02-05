using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.Entity;

public partial class BiometricConnectionMaster
{
    public int Id { get; set; }

    public Guid CompanyId { get; set; }

    public short? BranchId { get; set; }

    public int DeviceTypeId { get; set; }

    public byte[] EncryptedConnectionString { get; set; } = null!;

    public bool IsActive { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<BiometricPunchTableConfig> BiometricPunchTableConfigs { get; set; } = new List<BiometricPunchTableConfig>();
}
