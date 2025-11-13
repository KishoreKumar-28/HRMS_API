using System;
using System.Collections.Generic;

namespace HRMS_Domain.Models.DTOs.Permission
{
    /// <summary>
    /// Represents a permission module and its associated permissions.
    /// </summary>
    public class ModulePermissionListDto
    {
        public short ModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public List<PermissionItemDto> Permissions { get; set; } = new();
    }

    /// <summary>
    /// Represents a single permission item under a module.
    /// </summary>
    public class PermissionItemDto
    {
        public int PermissionId { get; set; }
        public string PermissionName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Represents a permission module with roles and their assigned permissions.
    /// </summary>
    public class ModuleRolePermissionDto
    {
        public short ModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public List<RoleAssignedPermissionDto> Roles { get; set; } = new();
    }

    /// <summary>
    /// Represents a role and its assigned permission IDs under a module.
    /// </summary>
    public class RoleAssignedPermissionDto
    {
        public short RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public List<int> AssignedPermissionIds { get; set; } = new();
    }

    /// <summary>
    /// Represents the payload for assigning permissions to roles within a module.
    /// </summary>
    public class ModuleRolePermissionSaveDto
    {
        public short ModuleId { get; set; }
        public List<RolePermissionAssignV2Dto> Roles { get; set; } = new();
    }

    /// <summary>
    /// Represents a role and its permissions for saving assignments.
    /// </summary>
    public class RolePermissionAssignV2Dto
    {
        public short RoleId { get; init; }
        public List<int> PermissionIds { get; init; } = new();
    }
    /// <summary>
    /// Represents a permission record.
    /// </summary>
    public class PermissionV2Dto
    {
        public int PermissionId { get; set; }
        public string PermissionName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short? ModuleId { get; set; }
        public string? ModuleName { get; set; }
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// DTO for creating a new permission.
    /// </summary>
    public class PermissionV2CreateDto
    {
        public string PermissionName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short ModuleId { get; set; }
    }

    /// <summary>
    /// DTO for updating an existing permission.
    /// </summary>
    public class PermissionV2UpdateDto
    {
        public int PermissionId { get; set; }
        public string PermissionName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public short ModuleId { get; set; }
        public bool IsActive { get; set; }
    }
}
