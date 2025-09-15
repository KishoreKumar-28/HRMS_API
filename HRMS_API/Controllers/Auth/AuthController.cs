using HRMS_Application.Interfaces.Auth;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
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
            if (request is null)
            {
                AppLogger.Warn("AuthController.Login | Request body is null");
                return BadRequest("Invalid login request.");
            }

            if (string.IsNullOrWhiteSpace(request.UserNameOrEmailOrEmpCode) || string.IsNullOrWhiteSpace(request.Password))
            {
                AppLogger.Warn("AuthController.Login | Missing username/email or password");
                return BadRequest("Username/email and password are required.");
            }

            AppLogger.Info($"AuthController.Login | User={request.UserNameOrEmailOrEmpCode}");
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

        [HttpPost("refresh")]
        [AllowAnonymous]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest req, CancellationToken ct)
        {
            var fromCookie = Request.Cookies.TryGetValue("hrms_refresh", out var cookieVal) ? cookieVal : null;
            var raw = string.IsNullOrWhiteSpace(req?.refreshToken) ? fromCookie : req!.refreshToken;

            if (string.IsNullOrWhiteSpace(raw))
            {
                AppLogger.Warn("AuthController.Refresh | Missing refresh token");
                return BadRequest("Refresh token is required.");
            }

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            var ua = Request.Headers.UserAgent.ToString();

            AppLogger.Info("AuthController.Refresh | Generating new access & refresh token");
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

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RevokeRequest req, CancellationToken ct)
        {
            var raw = string.IsNullOrWhiteSpace(req?.refreshToken)
                ? (Request.Cookies.TryGetValue("hrms_refresh", out var t) ? t : null)
                : req!.refreshToken;

            if (string.IsNullOrWhiteSpace(raw))
            {
                AppLogger.Warn("AuthController.Logout | No refresh token provided");
                return BadRequest("Refresh token is required.");
            }

            AppLogger.Info($"AuthController.Logout | User={_me.UserId}");
            await _auth.LogoutAsync(raw, ct);
            Response.Cookies.Delete("hrms_refresh");
            return NoContent();
        }

        [Authorize]
        [HttpPost("change-password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req, CancellationToken ct)
        {
            if (req is null)
            {
                AppLogger.Warn("AuthController.ChangePassword | Request body is null");
                return BadRequest("Invalid change password request.");
            }

            if (string.IsNullOrWhiteSpace(req.CurrentPassword) || string.IsNullOrWhiteSpace(req.NewPassword))
            {
                AppLogger.Warn("AuthController.ChangePassword | Missing current/new password");
                return BadRequest("Both current and new passwords are required.");
            }

            if (_me.UserId is null)
            {
                AppLogger.Warn("AuthController.ChangePassword | Unauthorized - no UserId in token");
                return Unauthorized("User not logged in.");
            }

            AppLogger.Info($"AuthController.ChangePassword | User={_me.UserId}");
            await _auth.ChangePasswordAsync(int.Parse(_me.UserId), req.CurrentPassword, req.NewPassword, ct);
            return NoContent();
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            if (_me.UserId is null)
            {
                AppLogger.Warn("AuthController.Me | Unauthorized - no UserId in token");
                return Unauthorized("User not logged in.");
            }

            AppLogger.Info($"AuthController.Me | User={_me.UserId}");
            return Ok(new
            {
                userId = _me.UserId,
                userName = _me.UserName,
                email = _me.Email,
                roles = _me.Roles
            });
        }
    }
}
