using HRMS_Application.Interfaces.Auth;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.JWT;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Auth;
using Microsoft.Extensions.Options;

namespace HRMS_Application.Services.Auth
{
    public sealed class AuthService : IAuthService
    {
        private readonly IAuthRepo _repo;
        private readonly IJwtService _jwt;
        private readonly JwtOptions _opt;

        public AuthService(IAuthRepo repo, IJwtService jwt, IOptions<JwtOptions> opt)
        {
            _repo = repo;
            _jwt = jwt;
            _opt = opt.Value;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.UserNameOrEmailOrEmpCode) || string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Username/email and password are required.");

            var user = await _repo.FindByUserOrEmailAsync(request.UserNameOrEmailOrEmpCode, ct)
                       ?? throw new UnauthorizedAccessException("Invalid credentials.");

            if (!PasswordHelper.Verify(request.Password, user.Password))
                throw new UnauthorizedAccessException("Invalid credentials.");

            var roleName = await _repo.GetRoleNameAsync(user.RoleId, ct);


            var identity = new JwtIdentity
            {
                UserId = user.UserId.ToString(),
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                RoleName = roleName,
                CompanyId = user.CompanyId,
                CompanyName = user.Company.Name?? string.Empty,
                BranchId = user.BranchId ?? 0,
                BranchName = user.Branch.BranchName ?? string.Empty,
                Roles = roleName is null ? Array.Empty<string>() : new[] { roleName }
            };

            var (access, accessExp) = _jwt.CreateAccessToken(identity);
            var refresh = _jwt.CreateRefreshToken();
            var refreshExp = DateTimeOffset.UtcNow.AddDays(_opt.RefreshTokenDays);

            await _repo.StoreRefreshTokenAsync(user.UserId, refresh, refreshExp, null, null, null, ct);

            return new AuthResponse(access, accessExp, refresh, refreshExp);
        }

        public async Task<AuthResponse> RefreshAsync(string? rawRefreshToken, string? ip, string? userAgent, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(rawRefreshToken))
                throw new UnauthorizedAccessException("Missing refresh token.");

            var current = await _repo.FindActiveRefreshTokenAsync(rawRefreshToken, ct)
                          ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");

            var user = await _repo.FindUserByIdAsync(current.UserId, ct)
                       ?? throw new UnauthorizedAccessException("User not found or inactive.");

            var roleName = await _repo.GetRoleNameAsync(user.RoleId, ct);

            var identity = new JwtIdentity
            {
                UserId = user.UserId.ToString(),
                UserName = user.UserName,
                Email = user.Email,
                RoleId = user.RoleId,
                RoleName = roleName,
                CompanyId = user.CompanyId,
                CompanyName = user.Company.Name ?? string.Empty,
                BranchId = user.BranchId ?? 0,
                BranchName = user.Branch.BranchName ?? string.Empty,
                Roles = roleName is null ? Array.Empty<string>() : new[] { roleName }
            };

            var (newAccess, newAccessExp) = _jwt.CreateAccessToken(identity);
            var newRefresh = _jwt.CreateRefreshToken();
            var newRefreshExp = DateTimeOffset.UtcNow.AddDays(_opt.RefreshTokenDays);

            await _repo.RotateRefreshTokenAsync(current.Id, current.UserId, newRefresh, newRefreshExp, ip, userAgent, current.DeviceId, ct);

            return new AuthResponse(newAccess, newAccessExp, newRefresh, newRefreshExp);
        }

        public async Task LogoutAsync(string? rawRefreshToken, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(rawRefreshToken)) return;
            var current = await _repo.FindActiveRefreshTokenAsync(rawRefreshToken, ct);
            if (current is null) return;
            await _repo.RevokeRefreshTokenAsync(current.Id, ct);
        }
    }
}
