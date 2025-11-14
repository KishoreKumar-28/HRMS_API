using System;

namespace HRMS_Domain.Models.DTOs.Permission
{
    /// <summary>
    /// Represents a permission module within the system.
    /// </summary>
    public class PermissionModuleDto
    {
        public short ModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// Represents the payload used to create a new permission module.
    /// </summary>
    public class PermissionModuleCreateDto
    {
        public string ModuleName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    /// <summary>
    /// Represents the payload used to update an existing permission module.
    /// </summary>
    public class PermissionModuleUpdateDto
    {
        public short ModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
