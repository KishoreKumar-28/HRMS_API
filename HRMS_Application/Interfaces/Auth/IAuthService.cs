using HRMS_Domain.Models.DTOs.Auth;
using System.Net;
using System.Threading;

namespace HRMS_Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);

        Task<AuthResponse>RefreshAsync(string? rawRefreshToken, IPAddress? ip, string? userAgent, CancellationToken ct = default);

        Task LogoutAsync(string? rawRefreshToken, CancellationToken ct = default);
        Task ChangePasswordAsync(int userId, string currentPassword, string newPassword, CancellationToken ct = default);
        Task ForgotPasswordAsync(string userOrEmail, CancellationToken ct = default);
        Task ResetPasswordAsync(string token, string newPassword, CancellationToken ct = default);
        Task<IEnumerable<string>> GetUserPermissionsAsync(int userId, CancellationToken ct = default);
    }
}
