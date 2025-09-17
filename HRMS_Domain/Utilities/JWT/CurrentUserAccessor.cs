using HRMS_Domain.Models.DTOs.JWT;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Net;
using System.Security.Claims;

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

        public string? Email =>
            User?.FindFirst(JwtClaims.Email)?.Value;

        public IEnumerable<string> Roles =>
            User?.FindAll(ClaimTypes.Role).Select(c => c.Value) ?? Enumerable.Empty<string>();

        public int UserIdInt()
        {
            if (string.IsNullOrWhiteSpace(UserId))
                throw new UnauthorizedAccessException("UserId claim missing.");

            if (int.TryParse(UserId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                return id;

            throw new UnauthorizedAccessException("UserId claim is not a valid Int32.");
        }

        public Guid CompanyId()
        {
            var cid = User?.FindFirst(JwtClaims.CompanyId)?.Value;
            if (string.IsNullOrWhiteSpace(cid))
                throw new UnauthorizedAccessException("CompanyId claim missing.");

            if (Guid.TryParse(cid, out var guid))
                return guid;

            throw new UnauthorizedAccessException("CompanyId claim is not a valid Guid.");
        }

        public int BranchId()
        {
            var bid = User?.FindFirst(JwtClaims.BranchId)?.Value;
            if (string.IsNullOrWhiteSpace(bid))
                throw new UnauthorizedAccessException("BranchId claim missing.");

            if (int.TryParse(bid, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                return id;

            throw new UnauthorizedAccessException("BranchId claim is not a valid Int32.");
        }

        public string? CompanyName => User?.FindFirst(JwtClaims.CompanyName)?.Value;
        public string? BranchName => User?.FindFirst(JwtClaims.BranchName)?.Value;
        public IPAddress? IpAddress => _http.HttpContext?.Connection?.RemoteIpAddress;
        public string UserAgent => _http.HttpContext?.Request?.Headers["User-Agent"].ToString() ?? "unknown";
    }
}
