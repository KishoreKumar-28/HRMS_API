using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Masters
{
    public class RoleDto
    {
        public short RoleId { get; set; }
        public string RoleName { get; set; } = null!;
        public bool IsActive { get; set; }
        public bool? IsSuperAdmin { get; set; }
        public int CreatedBy { get; set; }
        public int? EditedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public long? ReasonId { get; set; }
        public Guid CompanyId { get; set; }
    }
    public class CreateRoleRequestDto
    {
        public string RoleName { get; set; } = string.Empty;
        public Guid? CompanyId { get; set; }
        public bool? IsSuperAdmin { get; set; }
        // Only SuperAdmin can set this
    }

    public class UpdateRoleRequestDto
    {
        public short RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool? IsSuperAdmin { get; set; } // only SuperAdmin can modify
    }

}
