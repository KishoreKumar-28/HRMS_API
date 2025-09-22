using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace HRMS_Domain.Models.DTOs.JWT
{
    public sealed class JwtIdentity
    {
        public required string UserId { get; init; }
        public required string UserName { get; init; }
        public string? Email { get; init; }
        public string? TenantId { get; init; }

        // Role Info
        public short? RoleId { get; init; }
        public string? RoleName { get; init; }
        public IEnumerable<string> Roles { get; init; } = Array.Empty<string>();

        // Company / Branch
        public Guid CompanyId { get; init; }
        public string CompanyName { get; init; } = string.Empty;
        public int BranchId { get; init; }
        public string BranchName { get; init; } = string.Empty;

        // Organization Hierarchy
        public int? DepartmentId { get; init; }
        public int? DesignationId { get; init; }
        public int? ReportingToId { get; init; }

        // Fine-grained permissions (dynamic)
        public IEnumerable<string> Permissions { get; init; } = Array.Empty<string>();

        public IEnumerable<Claim> ToClaims()
        {
            var claims = new List<Claim>
            {
                new(JwtClaims.UserId, UserId),
                new(JwtClaims.UserName, UserName),
                new(JwtClaims.CompanyId, CompanyId.ToString()),
                new(JwtClaims.CompanyName, CompanyName),
                new(JwtClaims.BranchId, BranchId.ToString()),
                new(JwtClaims.BranchName, BranchName)
            };

            if (!string.IsNullOrWhiteSpace(Email))
                claims.Add(new(JwtClaims.Email, Email));

            if (!string.IsNullOrWhiteSpace(TenantId))
                claims.Add(new(JwtClaims.TenantId, TenantId));

            if (RoleId.HasValue)
                claims.Add(new(JwtClaims.RoleId, RoleId.Value.ToString()));

            if (!string.IsNullOrWhiteSpace(RoleName))
                claims.Add(new(JwtClaims.RoleName, RoleName));

            if (DepartmentId.HasValue)
                claims.Add(new(JwtClaims.DepartmentId, DepartmentId.Value.ToString()));

            if (DesignationId.HasValue)
                claims.Add(new(JwtClaims.DesignationId, DesignationId.Value.ToString()));

            if (ReportingToId.HasValue)
                claims.Add(new(JwtClaims.ReportingToId, ReportingToId.Value.ToString()));

            foreach (var r in Roles)
                claims.Add(new(ClaimTypes.Role, r));

            foreach (var p in Permissions)
                claims.Add(new(JwtClaims.Permission, p));

            return claims;
        }
    }
}
