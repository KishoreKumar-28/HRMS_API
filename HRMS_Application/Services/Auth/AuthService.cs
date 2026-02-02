using HRMS_Application.Interfaces.Auth;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.JWT;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.CustomException;
using HRMS_Domain.Utilities.Email;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Auth;
using Microsoft.Extensions.Options;
using OfficeOpenXml.Packaging.Ionic.Zip;
using SendGrid.Helpers.Errors.Model;
using System.Net;
using static Dapper.SqlMapper;

namespace HRMS_Application.Services.Auth
{
    public sealed class AuthService : IAuthService
    {
        private readonly IAuthRepo _repo;
        private readonly IJwtService _jwt;
        private readonly JwtOptions _opt;
        private readonly IEmailSender _emailSender;
        private readonly PasswordResetOptions _resetOpt;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _me;
        private readonly PasswordResetRateLimitOptions _rateLimitOpt;

        public AuthService(
            IAuthRepo repo,
            IJwtService jwt,
            IOptions<JwtOptions> opt,
            IOptions<PasswordResetOptions> resetOpt,
            IOptions<PasswordResetRateLimitOptions> rateLimitOpt,
            IEmailSender emailSender,
            IAuditRepository audit,
            CurrentUserAccessor me)
        {
            _repo = repo;
            _jwt = jwt;
            _opt = opt.Value;
            _resetOpt = resetOpt.Value;
            _rateLimitOpt = rateLimitOpt.Value;
            _emailSender = emailSender;
            _audit = audit;
            _me = me;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            string roleName;
            Guid companyId;
            short? branchId;

            if (request.IsTempUser)
            {
                // TEMP USER LOGIN FLOW
                var tempUser = await _repo.FindTempUserAsync(request.UserNameOrEmailOrEmpCode, ct)
                    ?? throw new UnauthorizedAccessException("Invalid temp user credentials.");

                if (!PasswordHelper.Verify(request.Password, tempUser.PasswordHash))
                    throw new UnauthorizedAccessException("Invalid temp user credentials.");

                roleName = tempUser.Role?.RoleName ?? "TempUser";
                companyId = tempUser.CompanyId;
                branchId = tempUser.BranchId;

                var identity = new JwtIdentity
                {
                    UserId = tempUser.TempUserId.ToString(),
                    UserName = tempUser.UserName,
                    EmpCode = tempUser.EmployeeCode,
                    UserProfileUrl = string.Empty,          // Temp user has no profile image
                    Email = tempUser.Email,
                    RoleId = tempUser.RoleId,
                    RoleName = roleName,
                    Reportingmanager = null,         // Temp user doesn't have RM
                    CompanyId = tempUser.CompanyId,
                    CompanyName = tempUser.Company?.Name ?? string.Empty,
                    BranchId = tempUser.BranchId ?? 0,
                    BranchName = tempUser.Branch?.BranchName ?? string.Empty,
                    Roles = new[] { roleName },
                    EmployeeType = "TempUser"
                };

                var (access, accessExp) = _jwt.CreateAccessToken(identity);
                var refresh = _jwt.CreateRefreshToken();
                var refreshExp = DateTimeOffset.UtcNow.AddDays(_opt.RefreshTokenDays);

                var tokenEntity = new AuthToken
                {
                    TempUserId = tempUser.TempUserId,
                    UserId = null,
                    TokenHash = _repo.HashRawToken(refresh),
                    IssuedAt = DateTime.UtcNow,
                    ExpiresAt = refreshExp.UtcDateTime,
                    IpAddress = _me.IpAddress,
                    UserAgent = _me.UserAgent
                };

                await _repo.StoreRefreshTokenAsync(tokenEntity, ct);

                await _audit.AddAsync(
                    "TempUsers",
                    tempUser.TempUserId.ToString(),
                    null,
                    new { Login = "TempUserLogin" },
                    $"Temp user logged in | IP={_me.IpAddress} | UA={_me.UserAgent}",
                    tempUser.TempUserId,
                    ct);

                return new AuthResponse(access, accessExp, refresh, refreshExp, false);
            }
            else
            {
                // NORMAL USER FLOW
                var user = await _repo.FindByUserOrEmailAsync(request.UserNameOrEmailOrEmpCode, ct)
                           ?? throw new UnauthorizedAccessException("Invalid credentials.");

                if (!PasswordHelper.Verify(request.Password, user.Password))
                    throw new UnauthorizedAccessException("Invalid credentials.");

                roleName = await _repo.GetRoleNameAsync(user.RoleId, ct);
                companyId = user.CompanyId;
                branchId = user.BranchId;

                var identity = new JwtIdentity
                {
                    UserId = user.UserId.ToString(),
                    UserName = user.UserName,
                    EmpCode = user.EmployeeCode ?? string.Empty,
                    UserProfileUrl = user.ProfileImage ?? string.Empty,
                    Email = user.Email,
                    RoleId = user.RoleId,
                    RoleName = roleName,
                    Reportingmanager = user.ReportingToNavigation?.UserName,
                    CompanyId = user.CompanyId,
                    CompanyName = user.Company?.Name ?? string.Empty,
                    BranchId = user.BranchId ?? 0,
                    BranchName = user.Branch?.BranchName ?? string.Empty,
                    Roles = roleName is null ? Array.Empty<string>() : new[] { roleName },
                    ReportingToId = user.ReportingTo,
                    EmployeeType = user.EmpType?.EmpTypeName,
                    EmpTypeId = user.EmpTypeId
                };

                var (access, accessExp) = _jwt.CreateAccessToken(identity);
                var refresh = _jwt.CreateRefreshToken();
                var refreshExp = DateTimeOffset.UtcNow.AddDays(_opt.RefreshTokenDays);

                var tokenEntity = new AuthToken
                {
                    UserId = user.UserId,
                    TempUserId = null,
                    TokenHash = _repo.HashRawToken(refresh),
                    IssuedAt = DateTime.UtcNow,
                    ExpiresAt = refreshExp.UtcDateTime,
                    IpAddress = _me.IpAddress,
                    UserAgent = _me.UserAgent
                };

                await _repo.StoreRefreshTokenAsync(tokenEntity, ct);

                await _audit.AddAsync(
                    "Users",
                    user.UserId.ToString(),
                    null,
                    new { Login = "Success" },
                    $"User logged in | IP={_me.IpAddress} | UA={_me.UserAgent}",
                    user.UserId,
                    ct);

                return new AuthResponse(access, accessExp, refresh, refreshExp, user.FirstLogin ?? false);
            }
        }

        public async Task<AuthResponse> RefreshAsync(string? rawRefreshToken, IPAddress? ip, string? userAgent, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(rawRefreshToken))
                throw new UnauthorizedAccessException("Missing refresh token.");

            var current = await _repo.FindActiveRefreshTokenAsync(rawRefreshToken, ct)
                          ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            User? user = null;
            TempUser? tempUser = null;

            if (current.UserId != null)
            {
                user = await _repo.FindUserByIdAsync(current.UserId.Value, ct)
                    ?? throw new UnauthorizedAccessException("User not found or inactive.");
            }
            else if (current.TempUserId != null)
            {
                tempUser = await _repo.FindTempUserByIdAsync(current.TempUserId.Value, ct)
                    ?? throw new UnauthorizedAccessException("Temp user not found or inactive.");
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid token owner.");
            }
            var roleName = await _repo.GetRoleNameAsync(user?.RoleId ?? tempUser?.RoleId, ct);
            JwtIdentity identity;
            if (user != null)
            {
                // NORMAL USER REFRESH
                identity = new JwtIdentity
                {
                    UserId = user.UserId.ToString(),
                    UserName = user.UserName,
                    EmpCode = user.EmployeeCode ?? string.Empty,
                    UserProfileUrl = user.ProfileImage ?? string.Empty,
                    Email = user.Email,
                    RoleId = user.RoleId,
                    RoleName = roleName,
                    Reportingmanager = user.ReportingToNavigation?.UserName,
                    CompanyId = user.CompanyId,
                    CompanyName = user.Company?.Name ?? string.Empty,
                    BranchId = user.BranchId ?? 0,
                    BranchName = user.Branch?.BranchName ?? string.Empty,
                    Roles = roleName is null ? [] : [roleName],
                    ReportingToId = user.ReportingTo,
                    EmployeeType = user.EmpType?.EmpTypeName ?? string.Empty,
                    EmpTypeId = user.EmpTypeId
                };
            }
            else
            {
                // TEMP USER REFRESH
                identity = new JwtIdentity
                {
                    UserId = tempUser?.TempUserId.ToString() ?? string.Empty,
                    UserName = tempUser?.UserName ?? string.Empty,
                    UserProfileUrl = string.Empty, // temp user no profile pic
                    Email = tempUser?.Email ?? string.Empty,
                    RoleId = tempUser?.RoleId ?? 0,
                    RoleName = tempUser?.Role?.RoleName ?? "TempUser",
                    CompanyId = tempUser?.CompanyId ?? new Guid(),
                    CompanyName = tempUser?.Company?.Name ?? string.Empty,
                    BranchId = tempUser?.BranchId ?? 0,
                    BranchName = tempUser?.Branch?.BranchName ?? string.Empty,
                    Roles = [tempUser?.Role?.RoleName ?? "TempUser"],
                    EmpCode = tempUser?.EmployeeCode ?? string.Empty,
                    Reportingmanager = null,         // Temp user doesn't have RM
                    EmployeeType = "TempUser"
                };
            }
            var (newAccess, newAccessExp) = _jwt.CreateAccessToken(identity);

            var newRefresh = _jwt.CreateRefreshToken();
            var newRefreshExp = DateTimeOffset.UtcNow.AddDays(_opt.RefreshTokenDays);

            var currentEntity = await _repo.GetRefreshTokenByIdAsync(current.Id, ct);
            currentEntity.RevokedAt = DateTime.UtcNow;
            currentEntity.ReplacedByHash = _repo.HashRawToken(newRefresh);

            var replacement = new AuthToken
            {
                UserId = user?.UserId,
                TempUserId = tempUser?.TempUserId,
                TokenHash = _repo.HashRawToken(newRefresh),
                IssuedAt = DateTime.UtcNow,
                ExpiresAt = newRefreshExp.UtcDateTime,
                IpAddress = _me.IpAddress,
                UserAgent = _me.UserAgent,
                DeviceId = currentEntity.DeviceId
            };

            await _repo.AddReplacementTokenAsync(replacement, ct);

            await _audit.AddAsync(
                "AuthTokens",
                replacement.Id.ToString(),
                null,
                new { Status = "Refreshed" },
                $"Token refreshed | IP={_me.IpAddress} | UA={_me.UserAgent}",
                (int)(user?.UserId ?? tempUser?.TempUserId),
                ct);

            return new AuthResponse(newAccess, newAccessExp, newRefresh, newRefreshExp, user?.FirstLogin ?? false);
        }

        public async Task LogoutAsync(string? rawRefreshToken, CancellationToken ct = default)
        {
            var current = await _repo.FindActiveRefreshTokenAsync(rawRefreshToken!, ct);
            if (current is null) return;
            current.RevokedAt = DateTime.UtcNow;
            current.IpAddress = _me.IpAddress;
            current.UserAgent = _me.UserAgent;

            await _repo.RevokeRefreshTokenAsync(current.Id, ct);

            await _audit.AddAsync(
       "AuthTokens",
       current.Id.ToString(),
       new { Status = "Active" },
       new { Status = "Revoked" },
       $"User logged out from IP={_me.IpAddress}, UA={_me.UserAgent}",
       (int)(current?.UserId ?? current?.TempUserId),
       ct);
        }

        public async Task ChangePasswordAsync(int userId, string currentPassword, string newPassword, CancellationToken ct = default)
        {
            var user = await _repo.FindUserByIdAsync(userId, ct)
                       ?? throw new UnauthorizedAccessException("User not found or inactive.");

            if (!PasswordHelper.Verify(currentPassword, user.Password))
                throw new BadRequestException("Current password is incorrect.");

            if (PasswordHelper.Verify(newPassword, user.Password))
                throw new InvalidOperationException("New password cannot be the same as the current password.");

            var hashed = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _repo.UpdatePasswordAsync(userId, hashed, ct);

            await _audit.AddAsync(
                "Users",
                user.UserId.ToString(),
                new { Password = "*****" },
                new { Password = "*****" },
                $"User changed password from IP={_me.IpAddress}, UA={_me.UserAgent}",
                user.UserId,
                ct);
        }

        public async Task ForgotPasswordAsync(string userOrEmail, CancellationToken ct = default)
        {
            try
            {


                var user = await _repo.FindByUserOrEmailAsync(userOrEmail, ct)
                           ?? throw new ArgumentException("User not found");

                var last = await _repo.GetLatestResetRequestAsync(user.UserId, ct);
                var attemptsLastHour = await _repo.GetResetRequestCountLastHourAsync(user.UserId, ct);

                // enforce max per hour
                if (attemptsLastHour >= _rateLimitOpt.MaxAttemptsPerHour)
                    throw new TooManyRequestsException("Too many reset attempts. Try again later.");

                // handle cooldown logic
                if (last != null)
                {
                    int index = Math.Min(last.AttemptCount - 1, _rateLimitOpt.CooldownsInSeconds.Length - 1);
                    int requiredCooldown = _rateLimitOpt.CooldownsInSeconds[index];

                    var timeSinceLast = DateTime.UtcNow - (last.LastRequestedAt ?? last.CreatedAt);

                    if (timeSinceLast.TotalSeconds < requiredCooldown)
                    {
                        int wait = requiredCooldown - (int)timeSinceLast.TotalSeconds;
                        throw new InvalidOperationException($"A reset link was already sent. Please wait {wait} seconds.");
                    }
                }

                // generate token
                string token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
                DateTime expiresAt = DateTime.UtcNow.AddHours(_resetOpt.ExpiryHours);

                int attemptCount = (last?.AttemptCount ?? 0) + 1;

                var resetEntity = await _repo.CreatePasswordResetRequestAsync(
                    user.UserId,
                    user.CompanyId,
                    user.BranchId,
                    token,
                    expiresAt,
                    attemptCount,
                    ct);

                string resetUrl =
                    $"{_resetOpt.BaseUrl.TrimEnd('/')}{_resetOpt.ResetPath}?token={token}&companyId={user.CompanyId}&branchId={user.BranchId}";

                var emailConfig = await _me.GetEmailConfigurationAsync(
                    user.CompanyId, user.BranchId,
                    ModuleConstants.Authentication, ModuleConstants.ForgotPassword,
                    ct);

                string htmlBody = emailConfig.Body
                    .Replace("{{UserName}}", user.UserName ?? string.Empty)
                    .Replace("{{UserEmail}}", user.Email ?? string.Empty)
                    .Replace("{{ResetUrl}}", resetUrl)
                    .Replace("{{ExpiryHours}}", _resetOpt.ExpiryHours.ToString())
                    .Replace("{{CurrentYear}}", DateTime.UtcNow.Year.ToString());

                await _emailSender.SendEmail(
                    user.Email,
                    emailConfig.Subject,
                    htmlBody,
                    emailConfig.ToAddress,
                    emailConfig.CcAddress,
                    emailConfig.BccAddress,
                    emailConfig.FromAddress,
                    emailConfig.FromName,
                    ct, null);
            }
            catch (EmailSendFailedException ex)
            {
                AppLogger.Error("Email sending failed in ForgotPasswordAsync", ex);
                throw new Exception("Unable to send reset link at the moment. Please try again later or contact support.");
            }
        }
        public async Task ResetPasswordAsync(string token, string newPassword, CancellationToken ct = default)
        {
            var entity = await _repo.GetValidPasswordResetTokenAsync(token, ct)
                         ?? throw new UnauthorizedAccessException("Invalid or expired reset token");

            var dbUser = await _repo.FindUserByIdAsync(entity.UserId, ct)
                        ?? throw new UnauthorizedAccessException("User not found or inactive.");

            if (dbUser.CompanyId != entity.CompanyId || dbUser.BranchId != entity.BranchId)
                throw new UnauthorizedAccessException("Company/Branch mismatch for password reset.");

            if (PasswordHelper.Verify(newPassword, dbUser.Password))
                throw new InvalidOperationException("New password cannot be the same as the old password.");

            var hashed = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await _repo.UpdatePasswordAsync(entity.UserId, hashed, ct);
            await _repo.MarkPasswordResetTokenUsedAsync(entity.Id, ct);

            await _audit.AddAsync("PasswordResetTokens", entity.Id.ToString(), new { Status = "Issued" }, new { Status = "Used" },
                $"Password reset completed from IP={_me.IpAddress}, UA={_me.UserAgent}", dbUser.UserId, ct);
        }

        public async Task<IEnumerable<string>> GetUserPermissionsAsync(int userId, CancellationToken ct = default)
        {
            var user = await _repo.FindUserByIdAsync(userId, ct)
                       ?? throw new UnauthorizedAccessException("User not found or inactive.");

            var roleName = await _repo.GetRoleNameAsync(user.RoleId, ct);
            if (roleName?.Equals("Super Admin", StringComparison.OrdinalIgnoreCase) == true)
                return new[] { "ALL" };

            return await _repo.GetPermissionsByRoleIdAsync((short)(user.RoleId ?? 0), ct);
        }

    }
}
