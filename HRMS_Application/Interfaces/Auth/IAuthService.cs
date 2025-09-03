using HRMS_Domain.Models.DTOs.Auth;
using System.Threading;

namespace HRMS_Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);

        /// <summary>Validate + rotate refresh token, return new access/refresh pair.</summary>
        Task<(string accessToken, DateTimeOffset accessExpiresAt,
              string refreshToken, DateTimeOffset refreshExpiresAt)>
        RefreshAsync(string? rawRefreshToken, string? ip, string? userAgent, CancellationToken ct = default);

        /// <summary>Revoke a refresh token (from body or cookie).</summary>
        Task LogoutAsync(string? rawRefreshToken, CancellationToken ct = default);
    }
}
