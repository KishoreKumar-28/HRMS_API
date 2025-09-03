using HRMS_Domain.Models.DTOs.JWT;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.JWT
{
    public sealed class CurrentUserAccessor
    {
        private readonly IHttpContextAccessor _http;
        public CurrentUserAccessor(IHttpContextAccessor http) => _http = http;

        public ClaimsPrincipal? User => _http.HttpContext?.User;
        public string? UserId =>
            User?.FindFirst(JwtClaims.UserId)?.Value
            ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public string? UserName =>
            User?.FindFirst(JwtClaims.UserName)?.Value
            ?? User?.Identity?.Name;

        public IEnumerable<string> Roles =>
            User?.FindAll(ClaimTypes.Role).Select(c => c.Value) ?? Enumerable.Empty<string>();
        public int UserIdInt()
        {
            if (string.IsNullOrWhiteSpace(UserId))
                throw new UnauthorizedAccessException("UserId claim missing.");

            if (int.TryParse(
                    UserId,
                    System.Globalization.NumberStyles.Integer,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var id))
            {
                return id;
            }

            throw new UnauthorizedAccessException("UserId claim is not a valid Int32.");
        }
    }
}
