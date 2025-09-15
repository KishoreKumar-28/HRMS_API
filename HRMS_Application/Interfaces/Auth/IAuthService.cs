using HRMS_Domain.Models.DTOs.Auth;
using System.Threading;

namespace HRMS_Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);

        Task<AuthResponse>RefreshAsync(string? rawRefreshToken, string? ip, string? userAgent, CancellationToken ct = default);

        Task LogoutAsync(string? rawRefreshToken, CancellationToken ct = default);
        Task ChangePasswordAsync(int userId, string currentPassword, string newPassword, CancellationToken ct = default);
    }
}
