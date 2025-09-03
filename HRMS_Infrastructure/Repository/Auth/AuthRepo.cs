using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Auth;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Auth
{
    public sealed class AuthRepo : IAuthRepo
    {
        private readonly HRMSDbContext _db;
        public AuthRepo(HRMSDbContext db) => _db = db;

        // Users & roles
        public Task<User?> FindByUserOrEmailAsync(string userOrEmail, CancellationToken ct = default)
            => _db.Users.AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.IsActive == true &&
                    (u.UserName == userOrEmail || u.Email == userOrEmail || u.EmployeeCode == userOrEmail), ct);

        public Task<User?> FindUserByIdAsync(long userId, CancellationToken ct = default)
            => _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive == true, ct);

        public async Task<string?> GetRoleNameAsync(short? roleId, CancellationToken ct = default)
        {
            if (roleId is null) return null;
            return await _db.Roles.AsNoTracking()
                .Where(r => r.RoleId == roleId)
                .Select(r => r.Role1) // scaffolded column name for "Role"
                .FirstOrDefaultAsync(ct);
        }

        // Helpers
        private static string HashToken(string raw)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return Convert.ToHexString(bytes);
        }

        private static IPAddress? ParseIpOrNull(string? ip) =>
            IPAddress.TryParse(ip, out var parsed) ? parsed : null;

        // AuthToken ops
        public async Task StoreRefreshTokenAsync(
            long userId,
            string rawRefreshToken,
            DateTimeOffset expiresAt,
            string? ip,
            string? userAgent,
            string? deviceId,
            CancellationToken ct = default)
        {
            var entity = new AuthToken
            {
                UserId = userId,
                TokenHash = HashToken(rawRefreshToken),
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt.UtcDateTime,
                IpAddress = ParseIpOrNull(ip),
                UserAgent = userAgent,
                DeviceId = deviceId
            };
            _db.AuthTokens.Add(entity);
            await _db.SaveChangesAsync(ct);
        }

        public Task<AuthToken?> FindActiveRefreshTokenAsync(
            string rawRefreshToken,
            CancellationToken ct = default)
        {
            var hash = HashToken(rawRefreshToken);

            return _db.AuthTokens
                .AsNoTracking()
                .Where(t =>
                    t.TokenHash == hash &&
                    t.RevokedAt == null &&
                    t.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(t => t.IssuedAt)
                .FirstOrDefaultAsync(ct);
        }

        public async Task RotateRefreshTokenAsync(
            long currentId,
            long userId,
            string newRawRefreshToken,
            DateTimeOffset newExpiresAt,
            string? ip,
            string? userAgent,
            string? deviceId,
            CancellationToken ct = default)
        {
            var newHash = HashToken(newRawRefreshToken);

            await using var tx = await _db.Database.BeginTransactionAsync(ct);

            var current = await _db.AuthTokens.FirstOrDefaultAsync(x => x.Id == currentId, ct)
                          ?? throw new InvalidOperationException("Current refresh token not found.");

            current.RevokedAt = DateTime.UtcNow;
            current.ReplacedByHash = newHash;

            var replacement = new AuthToken
            {
                UserId = userId,
                TokenHash = newHash,
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = newExpiresAt.UtcDateTime,
                IpAddress = ParseIpOrNull(ip),
                UserAgent = userAgent,
                DeviceId = deviceId ?? current.DeviceId
            };

            _db.AuthTokens.Add(replacement);
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }

        public async Task RevokeRefreshTokenAsync(long currentId, CancellationToken ct = default)
        {
            var current = await _db.AuthTokens.FirstOrDefaultAsync(x => x.Id == currentId, ct);
            if (current is null) return;

            current.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
    }
}
