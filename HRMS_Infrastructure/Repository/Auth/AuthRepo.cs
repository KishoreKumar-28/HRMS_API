using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Auth;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace HRMS_Infrastructure.Repository.Auth
{
    public sealed class AuthRepo : IAuthRepo
    {
        private readonly HRMSDbContext _db;
        public AuthRepo(HRMSDbContext db) => _db = db;

        public Task<User?> FindByUserOrEmailAsync(string userOrEmail, CancellationToken ct = default)
        {
            return _db.Users.AsNoTracking()
                .Include(x => x.Company)
                .Include(x => x.Branch)
                .Include(x => x.ReportingToNavigation)
                .Include(x=>x.EmpType)
                .FirstOrDefaultAsync(u =>
                    u.IsActive == true &&
                    (u.Email == userOrEmail || u.EmployeeCode == userOrEmail),
                    ct);
        }

        public Task<User?> FindUserByIdAsync(int userId, CancellationToken ct = default)
        {
            return _db.Users.AsNoTracking()
                .Include(x => x.Company)
                .Include(x => x.Branch)
                .Include(x => x.ReportingToNavigation)
                .Include(x => x.EmpType)
                .FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive == true, ct);
        }

        public async Task<string?> GetRoleNameAsync(short? roleId, CancellationToken ct = default)
        {
            if (roleId is null) return null;
            return await _db.Roles.AsNoTracking()
                .Where(r => r.RoleId == roleId)
                .Select(r => r.RoleName)
                .FirstOrDefaultAsync(ct);
        }

        private static string HashToken(string raw)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return Convert.ToHexString(bytes);
        }

        private static IPAddress? ParseIpOrNull(string? ip) =>
            IPAddress.TryParse(ip, out var parsed) ? parsed : null;

        public async Task<AuthToken> StoreRefreshTokenAsync(AuthToken entity, CancellationToken ct = default)
        {
            _db.AuthTokens.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public Task<AuthToken?> FindActiveRefreshTokenAsync(string rawRefreshToken, CancellationToken ct = default)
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

        public async Task<AuthToken> GetRefreshTokenByIdAsync(long currentId, CancellationToken ct = default)
        {
            return await _db.AuthTokens.FirstOrDefaultAsync(x => x.Id == currentId, ct)
                   ?? throw new InvalidOperationException("Refresh token not found.");
        }

        public async Task<AuthToken> AddReplacementTokenAsync(AuthToken entity, CancellationToken ct = default)
        {
            _db.AuthTokens.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<AuthToken?> RevokeRefreshTokenAsync(long currentId, CancellationToken ct = default)
        {
            var current = await _db.AuthTokens.FirstOrDefaultAsync(x => x.Id == currentId, ct);
            if (current is null) return null;

            current.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return current;
        }

        public async Task UpdatePasswordAsync(int userId, string hashedPassword, CancellationToken ct = default)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive == true, ct);
            if (user is null)
                throw new InvalidOperationException("User not found or inactive.");

            user.Password = hashedPassword;
            user.EditedAt = DateTime.UtcNow;
            user.FirstLogin = false;
            await _db.SaveChangesAsync(ct);
        }

        public async Task<PasswordResetToken> StorePasswordResetTokenAsync(int userId, Guid companyId, short? branchId, string token, DateTime expiresAt, CancellationToken ct = default)
        {
            var entity = new PasswordResetToken
            {
                UserId = userId,
                CompanyId = companyId,
                BranchId = branchId,
                Token = token,
                ExpiresAt = expiresAt
            };

            _db.PasswordResetTokens.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public Task<PasswordResetToken?> GetValidPasswordResetTokenAsync(string token, CancellationToken ct = default)
        {
            return _db.PasswordResetTokens
                .FirstOrDefaultAsync(x =>
                    x.Token == token &&
                    x.IsUsed == false &&
                    x.ExpiresAt > DateTime.UtcNow, ct);
        }

        public async Task MarkPasswordResetTokenUsedAsync(long id, CancellationToken ct = default)
        {
            var entity = await _db.PasswordResetTokens.FirstOrDefaultAsync(x => x.Id == id, ct);
            if (entity is not null)
            {
                entity.IsUsed = true;
                await _db.SaveChangesAsync(ct);
            }
        }

        public async Task<List<string>> GetPermissionsByRoleIdAsync(short roleId, CancellationToken ct)
        {
            return await _db.RolePermissions
                .Where(rp => rp.RoleId == roleId && rp.IsActive)
                .Include(rp => rp.Permission)
                .Select(rp => rp.Permission.PermissionName)
                .ToListAsync(ct);
        }
        public async Task<PasswordResetToken?> GetLatestResetRequestAsync(int userId, CancellationToken ct)
        {
            return await _db.PasswordResetTokens
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(ct);
        }
        public Task<int> GetResetRequestCountLastHourAsync(int userId, CancellationToken ct)
        {
            return _db.PasswordResetTokens
                .CountAsync(x =>
                    x.UserId == userId &&
                    x.CreatedAt > DateTime.UtcNow.AddHours(-1),
                    ct);
        }
        public async Task<PasswordResetToken> CreatePasswordResetRequestAsync(
    int userId,
    Guid companyId,
    short? branchId,
    string token,
    DateTime expiresAt,
    int attemptCount,
    CancellationToken ct)
        {
            var entity = new PasswordResetToken
            {
                UserId = userId,
                CompanyId = companyId,
                BranchId = branchId,
                Token = token,
                ExpiresAt = expiresAt,
                CreatedAt = DateTime.UtcNow,
                LastRequestedAt = DateTime.UtcNow,
                AttemptCount = attemptCount
            };

            _db.PasswordResetTokens.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public Task<TempUser?> FindTempUserAsync(string userOrEmailOrEmpCode, CancellationToken ct = default)
        {
            return _db.TempUsers
                .Include(t => t.Company)
                .Include(t => t.Branch)
                .Include(t => t.Role)
                .AsNoTracking()
                .FirstOrDefaultAsync(t =>
                    t.IsActive == true &&
                    (t.Email == userOrEmailOrEmpCode ||
                     t.EmployeeCode == userOrEmailOrEmpCode),
                    ct);
        }
        public Task<TempUser?> FindTempUserByIdAsync(int tempUserId, CancellationToken ct = default)
        {
            return _db.TempUsers.AsNoTracking()
                .Include(t => t.Company)
                .Include(t => t.Branch)
                .Include(t => t.Role)
                .FirstOrDefaultAsync(t => t.TempUserId == tempUserId && t.IsActive == true, ct);
        }
        public string HashRawToken(string raw) => HashToken(raw);
        public IPAddress? ParseIp(string? ip) => ParseIpOrNull(ip);
    }
}
