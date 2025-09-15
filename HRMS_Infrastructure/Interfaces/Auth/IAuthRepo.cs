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

        string HashRawToken(string raw);
        IPAddress? ParseIp(string? ip);
    }
}
