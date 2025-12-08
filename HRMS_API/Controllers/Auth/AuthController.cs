using HRMS_Application.Interfaces.Auth;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Models.DTOs.RateLimiting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace HRMS_API.Controllers
{
    /// <summary>
    /// Controller responsible for handling authentication-related operations such as login, logout, token refresh, and password management.
    /// </summary>
    [ApiController]
    [Route("api/auth")]
    [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
    public sealed class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly CurrentUserAccessor _me;

        /// <summary>  
        /// Initializes a new instance of the <see cref="AuthController"/> class.  
        /// </summary>  
        /// <param name="auth">The authentication service to handle authentication-related operations.</param>  
        /// <param name="me">The accessor for the current user's context and information.</param>  
        public AuthController(IAuthService auth, CurrentUserAccessor me)
        {
            _auth = auth;
            _me = me;
        }

        /// <summary>  
        /// Authenticates a user based on the provided login request and returns an authentication response.  
        /// </summary>  
        [HttpPost("login")]
        [AllowAnonymous]
        //[EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                AppLogger.Warn("Login request failed validation.");
                return BadRequest(ModelState);
            }

            AppLogger.Info($"AuthController.Login | UserOrEmail={request.UserNameOrEmailOrEmpCode}, IP={_me.IpAddress}, UA={_me.UserAgent}");
            var resp = await _auth.LoginAsync(request, ct);

            Response.Cookies.Append("hrms_refresh", resp.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = resp.RefreshExpiresAt
            });

            return Ok(resp);
        }

        /// <summary>  
        /// Refreshes the authentication tokens using the provided refresh token or the one stored in cookies.  
        /// </summary>  
        [HttpPost("refresh")]
        [AllowAnonymous]
        //[EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest req, CancellationToken ct)
        {
            var fromCookie = Request.Cookies.TryGetValue("hrms_refresh", out var cookieVal) ? cookieVal : null;
            var raw = string.IsNullOrWhiteSpace(req?.refreshToken) ? fromCookie : req!.refreshToken;

            AppLogger.Info($"AuthController.Refresh | IP={_me.IpAddress}, UA={_me.UserAgent}");

            var (access, accessExp, refresh, refreshExp, IsFirstLogin) = await _auth.RefreshAsync(raw, _me.IpAddress, _me.UserAgent, ct);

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

        /// <summary>  
        /// Logs out the current user by revoking the refresh token and deleting the associated cookie.  
        /// </summary>  
        [Authorize]
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout([FromBody] RevokeRequest req, CancellationToken ct)
        {
            AppLogger.Info($"AuthController.Logout | User={_me.UserId}, IP={_me.IpAddress}, UA={_me.UserAgent}");

            var raw = string.IsNullOrWhiteSpace(req?.refreshToken)
                ? (Request.Cookies.TryGetValue("hrms_refresh", out var t) ? t : null)
                : req!.refreshToken;

            await _auth.LogoutAsync(raw, ct);
            Response.Cookies.Delete("hrms_refresh");
            return NoContent();
        }

        /// <summary>  
        /// Changes the password for the currently logged-in user.  
        /// </summary>  
        [Authorize]
        [HttpPost("change-password")]
        //[EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest req, CancellationToken ct)
        {
            if (_me.UserId is null)
            {
                AppLogger.Warn("ChangePassword attempted without login.");
                return Unauthorized("User not logged in.");
            }

            if (string.IsNullOrWhiteSpace(req.NewPassword) || string.IsNullOrWhiteSpace(req.CurrentPassword))
            {
                AppLogger.Warn("ChangePassword validation failed: missing fields.");
                return BadRequest("Current and new password are required.");
            }

            AppLogger.Info($"AuthController.ChangePassword | User={_me.UserId}, IP={_me.IpAddress}, UA={_me.UserAgent}");
            await _auth.ChangePasswordAsync(int.Parse(_me.UserId), req.CurrentPassword, req.NewPassword, ct);

            return Ok(new {message = "Password changed successfully"});
        }
        /// <summary>  
        /// Retrieves information about the currently logged-in user including roles and permissions.  
        /// </summary>  
        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Me(CancellationToken ct)
        {
            if (_me.UserId is null)
                return Unauthorized();

            AppLogger.Debug($"AuthController.Me | User={_me.UserId}, IP={_me.IpAddress}, UA={_me.UserAgent}");

            var permissions = await _auth.GetUserPermissionsAsync(int.Parse(_me.UserId), ct);

            return Ok(new
            {
                userId = _me.UserId,
                userName = _me.UserName,
                email = _me.Email,
                roles = _me.Roles,
                permissions
            });
        }

        /// <summary>
        /// Request a password reset link. Token will be emailed to the registered address.
        /// </summary>
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.UserNameOrEmailOrEmpCode))
            {
                AppLogger.Warn("ForgotPassword | Missing username/email/empcode in request.");
                return BadRequest("Username or Email required");
            }

            AppLogger.Info($"ForgotPassword | Request received for UserOrEmail={req.UserNameOrEmailOrEmpCode}, IP={_me.IpAddress}, UA={_me.UserAgent}");

            await _auth.ForgotPasswordAsync(req.UserNameOrEmailOrEmpCode, ct);

            AppLogger.Info($"ForgotPassword | Email dispatched successfully for UserOrEmail={req.UserNameOrEmailOrEmpCode}");

            return Ok(new { message = "Password reset link sent to registered email" });
        }

        /// <summary>
        /// Reset password using a valid reset token.
        /// </summary>
        [HttpPost("reset-password")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Token) || string.IsNullOrWhiteSpace(req.NewPassword))
            {
                AppLogger.Warn("ResetPassword | Validation failed: missing token or new password.");
                return BadRequest("Token and new password are required");
            }

            AppLogger.Info($"ResetPassword | Attempting password reset | IP={_me.IpAddress}, UA={_me.UserAgent}");

            await _auth.ResetPasswordAsync(req.Token, req.NewPassword, ct);

            AppLogger.Info("ResetPassword | Password reset completed successfully.");

            return NoContent();
        }
    }
}
