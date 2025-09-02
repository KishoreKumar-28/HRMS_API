using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.JWT
{
    public sealed class JwtIdentity
    {
        public required string UserId { get; init; }
        public required string UserName { get; init; }
        public string? Email { get; init; }
        public string? TenantId { get; init; }
        public IEnumerable<string> Roles { get; init; } = Array.Empty<string>();

        public IEnumerable<Claim> ToClaims()
        {
            var claims = new List<Claim>
        {
            new(JwtClaims.UserId, UserId),
            new(JwtClaims.UserName, UserName),
        };
            if (!string.IsNullOrWhiteSpace(Email)) claims.Add(new(ClaimTypes.Email, Email!));
            if (!string.IsNullOrWhiteSpace(TenantId)) claims.Add(new(JwtClaims.TenantId, TenantId!));
            foreach (var r in Roles) claims.Add(new(ClaimTypes.Role, r));
            return claims;
        }
    }
}
