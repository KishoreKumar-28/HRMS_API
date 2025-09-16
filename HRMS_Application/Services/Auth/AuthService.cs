using HRMS_Application.Interfaces.Auth;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.JWT;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Auth;
using Microsoft.Extensions.Options;

namespace HRMS_Application.Services.Auth
{
    public sealed class AuthService : IAuthService
    {
        private readonly IAuthRepo _repo;
        private readonly IJwtService _jwt;
        private readonly JwtOptions _opt;
        private readonly IEmailSender _emailSender;
        private readonly PasswordResetOptions _resetOpt;


        public AuthService(IAuthRepo repo, IJwtService jwt, IOptions<JwtOptions> opt, IOptions<PasswordResetOptions> resetOpt, IEmailSender emailSender)
        {
            _repo = repo;
            _jwt = jwt;
            _opt = opt.Value;
            _resetOpt = resetOpt.Value;
            _emailSender = emailSender;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            AppLogger.Info("AuthService.LoginAsync | Started");

            if (string.IsNullOrWhiteSpace(request.UserNameOrEmailOrEmpCode) || string.IsNullOrWhiteSpace(request.Password))
            {
                AppLogger.Warn("AuthService.LoginAsync | Missing username/email or password");
                throw new ArgumentException("Username/email and password are required.");
            }

            var user = await _repo.FindByUserOrEmailAsync(request.UserNameOrEmailOrEmpCode, ct)
                       ?? throw new UnauthorizedAccessException("Invalid credentials.");

            if (!PasswordHelper.Verify(request.Password, user.Password))
            {
                AppLogger.Warn($"AuthService.LoginAsync | Invalid password for user {request.UserNameOrEmailOrEmpCode}");
                throw new UnauthorizedAccessException("Invalid credentials.");
            }

            var roleName = await _repo.GetRoleNameAsync(user.RoleId, ct);

            AppLogger.Info($"AuthService.LoginAsync | Authenticated User={user.UserId}, Role={roleName}");

            var identity = new JwtIdentity
            {
                UserId = user.UserId.ToString(),
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                RoleName = roleName,
                CompanyId = user.CompanyId,
                CompanyName = user.Company?.Name ?? string.Empty,
                BranchId = user.BranchId ?? 0,
                BranchName = user.Branch?.BranchName ?? string.Empty,
                Roles = roleName is null ? Array.Empty<string>() : new[] { roleName }
            };

            var (access, accessExp) = _jwt.CreateAccessToken(identity);
            var refresh = _jwt.CreateRefreshToken();
            var refreshExp = DateTimeOffset.UtcNow.AddDays(_opt.RefreshTokenDays);

            var tokenEntity = new AuthToken
            {
                UserId = user.UserId,
                TokenHash = _repo.HashRawToken(refresh),
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = refreshExp.UtcDateTime
            };

            await _repo.StoreRefreshTokenAsync(tokenEntity, ct);

            AppLogger.Info($"AuthService.LoginAsync | Completed | User={user.UserId}");

            return new AuthResponse(access, accessExp, refresh, refreshExp);
        }

        public async Task<AuthResponse> RefreshAsync(string? rawRefreshToken, string? ip, string? userAgent, CancellationToken ct = default)
        {
            AppLogger.Info("AuthService.RefreshAsync | Started");

            if (string.IsNullOrWhiteSpace(rawRefreshToken))
            {
                AppLogger.Warn("AuthService.RefreshAsync | Missing refresh token");
                throw new UnauthorizedAccessException("Missing refresh token.");
            }

            var current = await _repo.FindActiveRefreshTokenAsync(rawRefreshToken, ct)
                          ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            var user = await _repo.FindUserByIdAsync(current.UserId, ct)
                       ?? throw new UnauthorizedAccessException("User not found or inactive.");

            var roleName = await _repo.GetRoleNameAsync(user.RoleId, ct);

            AppLogger.Info($"AuthService.RefreshAsync | Valid refresh token for User={user.UserId}");

            var identity = new JwtIdentity
            {
                UserId = user.UserId.ToString(),
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                RoleName = roleName,
                CompanyId = user.CompanyId,
                CompanyName = user.Company?.Name ?? string.Empty,
                BranchId = user.BranchId ?? 0,
                BranchName = user.Branch?.BranchName ?? string.Empty,
                Roles = roleName is null ? Array.Empty<string>() : new[] { roleName }
            };

            var (newAccess, newAccessExp) = _jwt.CreateAccessToken(identity);
            var newRefresh = _jwt.CreateRefreshToken();
            var newRefreshExp = DateTimeOffset.UtcNow.AddDays(_opt.RefreshTokenDays);

            var currentEntity = await _repo.GetRefreshTokenByIdAsync(current.Id, ct);
            currentEntity.RevokedAt = DateTime.UtcNow;
            currentEntity.ReplacedByHash = _repo.HashRawToken(newRefresh);

            var replacement = new AuthToken
            {
                UserId = user.UserId,
                TokenHash = _repo.HashRawToken(newRefresh),
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = newRefreshExp.UtcDateTime,
                IpAddress = _repo.ParseIp(ip),
                UserAgent = userAgent,
                DeviceId = currentEntity.DeviceId
            };

            await _repo.AddReplacementTokenAsync(replacement, ct);

            AppLogger.Info($"AuthService.RefreshAsync | Completed | User={user.UserId}");

            return new AuthResponse(newAccess, newAccessExp, newRefresh, newRefreshExp);
        }

        public async Task LogoutAsync(string? rawRefreshToken, CancellationToken ct = default)
        {
            AppLogger.Info("AuthService.LogoutAsync | Started");

            if (string.IsNullOrWhiteSpace(rawRefreshToken))
            {
                AppLogger.Warn("AuthService.LogoutAsync | No refresh token provided");
                return;
            }

            var current = await _repo.FindActiveRefreshTokenAsync(rawRefreshToken, ct);
            if (current is null)
            {
                AppLogger.Warn("AuthService.LogoutAsync | No active refresh token found");
                return;
            }

            await _repo.RevokeRefreshTokenAsync(current.Id, ct);
            AppLogger.Info($"AuthService.LogoutAsync | Completed | Revoked TokenId={current.Id}");
        }

        public async Task ChangePasswordAsync(int userId, string currentPassword, string newPassword, CancellationToken ct = default)
        {
            AppLogger.Info($"AuthService.ChangePasswordAsync | Started | User={userId}");

            var user = await _repo.FindUserByIdAsync(userId, ct)
                       ?? throw new UnauthorizedAccessException("User not found or inactive.");

            if (!PasswordHelper.Verify(currentPassword, user.Password))
            {
                AppLogger.Warn($"AuthService.ChangePasswordAsync | Invalid current password | User={userId}");
                throw new UnauthorizedAccessException("Current password is incorrect.");
            }

            var hashed = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _repo.UpdatePasswordAsync(userId, hashed, ct);

            AppLogger.Info($"AuthService.ChangePasswordAsync | Completed | User={userId}");
        }

        public async Task ForgotPasswordAsync(string userOrEmail, CancellationToken ct = default)
        {
            var user = await _repo.FindByUserOrEmailAsync(userOrEmail, ct)
                       ?? throw new ArgumentException("User not found");

            var token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            var expiresAt = DateTime.UtcNow.AddHours(_resetOpt.ExpiryHours);

            await _repo.StorePasswordResetTokenAsync(user.UserId, user.CompanyId, (short?)user.BranchId, token, expiresAt, ct);

            var resetUrl = $"{_resetOpt.BaseUrl.TrimEnd('/')}{_resetOpt.ResetPath}?token={token}&companyId={user.CompanyId}&branchId={user.BranchId}";
            var htmlBody = EmailTemplates.BuildPasswordResetEmail(user.UserName, resetUrl, _resetOpt.ExpiryHours);

            await _emailSender.SendEmailAsync(
                   user.Email,
                   "Password Reset - HRMS",
                   htmlBody,
                   ct);

            AppLogger.Info($"ForgotPassword | Token generated for User={user.UserId} Company={user.CompanyId} Branch={user.BranchId}");
        }

        public async Task ResetPasswordAsync(string token, string newPassword, CancellationToken ct = default)
        {
            var entity = await _repo.GetValidPasswordResetTokenAsync(token, ct)
                         ?? throw new UnauthorizedAccessException("Invalid or expired reset token");

            var dbUser = await _repo.FindUserByIdAsync(entity.UserId, ct)
                        ?? throw new UnauthorizedAccessException("User not found or inactive.");

            if (dbUser.CompanyId != entity.CompanyId || dbUser.BranchId != entity.BranchId)
                throw new UnauthorizedAccessException("Company/Branch mismatch for password reset.");

            var hashed = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _repo.UpdatePasswordAsync(entity.UserId, hashed, ct);
            await _repo.MarkPasswordResetTokenUsedAsync(entity.Id, ct);

            AppLogger.Info($"ResetPassword | Successful for User={entity.UserId}, Company={entity.CompanyId}, Branch={entity.BranchId}");
        }

    }
}
