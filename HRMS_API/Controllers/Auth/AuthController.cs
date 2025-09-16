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
        /// <param name="auth">The authentication service to handle authentication logic.</param>
        /// <param name="me">The current user accessor to retrieve user-specific information.</param>

        public AuthController(IAuthService auth, CurrentUserAccessor me)
        {
            _auth = auth;
            _me = me;
        }

        /// <summary>  
        /// Authenticates a user based on the provided login request and returns an authentication response.  
        /// </summary>  
        /// <param name="request">The login request containing user credentials.</param>  
        /// <param name="ct">The cancellation token to cancel the operation.</param>  
        /// <returns>An <see cref="IActionResult"/> containing the authentication response or an error status.</returns>  
        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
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

            AppLogger.Info($"AuthController.Login | UserOrEmail={request.UserNameOrEmailOrEmpCode}");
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
        /// <param name="req">The refresh request containing the refresh token.</param>  
        /// <param name="ct">The cancellation token to cancel the operation.</param>  
        /// <returns>An <see cref="IActionResult"/> containing the new access and refresh tokens or an error status.</returns>  
        [HttpPost("refresh")]
        [AllowAnonymous]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest req, CancellationToken ct)
        {

            var fromCookie = Request.Cookies.TryGetValue("hrms_refresh", out var cookieVal) ? cookieVal : null;

            var raw = string.IsNullOrWhiteSpace(req?.refreshToken) ? fromCookie : req!.refreshToken;



            AppLogger.Info("AuthController.Refresh called.");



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

        /// <summary>  
        /// Logs out the current user by revoking the refresh token and deleting the associated cookie.  
        /// </summary>  
        /// <param name="req">The revoke request containing the refresh token to be invalidated.</param>  
        /// <param name="ct">The cancellation token to cancel the operation.</param>  
        /// <returns>An <see cref="IActionResult"/> indicating the result of the logout operation.</returns>  
        [Authorize]
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout([FromBody] RevokeRequest req, CancellationToken ct)
        {
            AppLogger.Info($"AuthController.Logout | User={_me.UserId}");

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
        /// <param name="req">The request containing the current and new passwords.</param>  
        /// <param name="ct">The cancellation token to cancel the operation.</param>  
        /// <returns>An <see cref="IActionResult"/> indicating the result of the password change operation.</returns>  
        [Authorize]
        [HttpPost("change-password")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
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

            AppLogger.Info($"AuthController.ChangePassword | User={_me.UserId}");
            await _auth.ChangePasswordAsync(int.Parse(_me.UserId), req.CurrentPassword, req.NewPassword, ct);

            return NoContent();
        }

        /// <summary>  
        /// Retrieves information about the currently logged-in user.  
        /// </summary>  
        /// <returns>An <see cref="IActionResult"/> containing the user's ID, username, and roles.</returns>  
        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult Me()
        {
            AppLogger.Debug($"AuthController.Me | User={_me.UserId}");
            return Ok(new
            {
                userId = _me.UserId,
                userName = _me.UserName,
                email = _me.Email,
                roles = _me.Roles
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
                return BadRequest("Username or Email required");

            await _auth.ForgotPasswordAsync(req.UserNameOrEmailOrEmpCode, ct);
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
                return BadRequest("Token and new password are required");

            await _auth.ResetPasswordAsync(req.Token, req.NewPassword, ct);
            return NoContent();
        }


    }
}
