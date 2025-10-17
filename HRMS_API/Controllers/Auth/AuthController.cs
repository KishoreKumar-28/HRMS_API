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
        /// <summary>  
        /// Initializes a new instance of the <see cref="AuthController"/> class.  
        /// </summary>  
        /// <param name="auth">The authentication service.</param>  
        /// <param name="me">The current user accessor.</param>  
        public AuthController(IAuthService auth, CurrentUserAccessor me) => (_auth, _me) = (auth, me);

        private readonly IAuthService _auth;
        private readonly CurrentUserAccessor _me;

        /// <summary>  
        /// Authenticates a user based on the provided login request and returns an authentication response.  
        /// </summary>  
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

        // Other methods remain unchanged.  
    }
}
