using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Auth
{
    public interface IAuthRepo
    {
        Task<User?> FindByUserOrEmailAsync(string userOrEmail, CancellationToken ct = default);
        Task<User?> FindUserByIdAsync(long userId, CancellationToken ct = default);
        Task<string?> GetRoleNameAsync(short? roleId, CancellationToken ct = default);

        Task StoreRefreshTokenAsync(
            long userId,
            string rawRefreshToken,
            DateTimeOffset expiresAt,
            string? ip,
            string? userAgent,
            string? deviceId,
            CancellationToken ct = default);

        Task<AuthToken?> FindActiveRefreshTokenAsync(
            string rawRefreshToken,
            CancellationToken ct = default);

        Task RotateRefreshTokenAsync(
            long currentId,
            long userId,
            string newRawRefreshToken,
            DateTimeOffset newExpiresAt,
            string? ip,
            string? userAgent,
            string? deviceId,
            CancellationToken ct = default);

        Task RevokeRefreshTokenAsync(long currentId, CancellationToken ct = default);
    }
}
