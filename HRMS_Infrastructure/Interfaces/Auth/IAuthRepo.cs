using HRMS_Domain.Models.Entity;
using System.Net;

namespace HRMS_Infrastructure.Interfaces.Auth
{
    public interface IAuthRepo
    {
        Task<User?> FindByUserOrEmailAsync(string userOrEmail, CancellationToken ct = default);
        Task<User?> FindUserByIdAsync(int userId, CancellationToken ct = default);
        Task<string?> GetRoleNameAsync(short? roleId, CancellationToken ct = default);

        Task<AuthToken> StoreRefreshTokenAsync(AuthToken entity, CancellationToken ct = default);
        Task<AuthToken?> FindActiveRefreshTokenAsync(string rawRefreshToken, CancellationToken ct = default);
        Task<AuthToken> GetRefreshTokenByIdAsync(long currentId, CancellationToken ct = default);
        Task<AuthToken> AddReplacementTokenAsync(AuthToken entity, CancellationToken ct = default);
        Task<AuthToken?> RevokeRefreshTokenAsync(long currentId, CancellationToken ct = default);
        Task UpdatePasswordAsync(int userId, string hashedPassword, CancellationToken ct = default);
        Task<PasswordResetToken> StorePasswordResetTokenAsync(int userId, Guid companyId, short? branchId, string token, DateTime expiresAt, CancellationToken ct = default);
        Task<PasswordResetToken?> GetValidPasswordResetTokenAsync(string token, CancellationToken ct = default);
        Task MarkPasswordResetTokenUsedAsync(long id, CancellationToken ct = default);
        Task<List<string>> GetPermissionsByRoleIdAsync(short roleId, CancellationToken ct);

        string HashRawToken(string raw);
        IPAddress? ParseIp(string? ip);
        Task<PasswordResetToken?> GetLatestResetRequestAsync(int userId, CancellationToken ct);
        Task<int> GetResetRequestCountLastHourAsync(int userId, CancellationToken ct);
        Task<PasswordResetToken> CreatePasswordResetRequestAsync(
            int userId, Guid companyId, short? branchId,
            string token, DateTime expiresAt, int attemptCount,
            CancellationToken ct);
        Task<TempUser?> FindTempUserAsync(string userOrEmailOrEmpCode, CancellationToken ct = default);
        Task<TempUser?> FindTempUserByIdAsync(int tempUserId, CancellationToken ct = default);
    }
}
