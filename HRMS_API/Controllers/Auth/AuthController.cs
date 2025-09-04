using HRMS_Application.Interfaces.Auth;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly CurrentUserAccessor _me;

        public AuthController(IAuthService auth, CurrentUserAccessor me)
        {
            _auth = auth;
            _me = me;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
        {
            var resp = await _auth.LoginAsync(request, ct);

            Response.Cookies.Append("hrms_refresh", resp.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddDays(7) 
            });

            return Ok(resp);
        }

        public sealed record RefreshRequest(string? refreshToken);

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest req, CancellationToken ct)
        {
            var fromCookie = Request.Cookies.TryGetValue("hrms_refresh", out var cookieVal) ? cookieVal : null;
            var raw = string.IsNullOrWhiteSpace(req?.refreshToken) ? fromCookie : req!.refreshToken;

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var ua = Request.Headers.UserAgent.ToString();

            var (access, accessExp, refresh, refreshExp) = await _auth.RefreshAsync(raw, ip, ua, ct);

            Response.Cookies.Append("hrms_refresh", refresh, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = refreshExp
            });

            return Ok(new
            {
                accessToken = access,
                accessTokenExpiresAt = accessExp,
                refreshToken = refresh,
                refreshTokenExpiresAt = refreshExp
            });
        }

        public sealed record RevokeRequest(string? refreshToken);

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RevokeRequest req, CancellationToken ct)
        {
            var raw = string.IsNullOrWhiteSpace(req?.refreshToken)
                ? (Request.Cookies.TryGetValue("hrms_refresh", out var t) ? t : null)
                : req!.refreshToken;

            await _auth.LogoutAsync(raw, ct);
            Response.Cookies.Delete("hrms_refresh");
            return NoContent();
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
            => Ok(new
            {
                userId = _me.UserId,
                userName = _me.UserName,
                roles = _me.Roles
            });
    }
}
