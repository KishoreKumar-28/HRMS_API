using HRMS_Application.Interfaces.Auth;
using HRMS_Domain.Models.DTOs.Auth;
using HRMS_Domain.Models.DTOs.JWT;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Auth
{
    public sealed class AuthService : IAuthService
    {
        private readonly IAuthRepo _users;
        private readonly IJwtService _jwt;

        public AuthService(IAuthRepo users, IJwtService jwt)
        {
            _users = users;
            _jwt = jwt;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.UserNameOrEmailOrEmpCode) || string.IsNullOrWhiteSpace(request.Password))
                throw new ArgumentException("Username/email and password are required.");

            var user = await _users.FindByUserOrEmailAsync(request.UserNameOrEmailOrEmpCode, ct)
                       ?? throw new UnauthorizedAccessException("Invalid credentials.");

            if (!PasswordHelper.Verify(request.Password, user.Password))
                throw new UnauthorizedAccessException("Invalid credentials.");

            var roleName = await _users.GetRoleNameAsync(user.RoleId, ct);

            var identity = new JwtIdentity
            {
                UserId = user.UserId.ToString(),
                UserName = user.UserName,
                Email = user.Email,
                Roles = roleName is null ? Array.Empty<string>() : new[] { roleName }
            };

            var (token, exp) = _jwt.CreateAccessToken(identity);
            var refresh = _jwt.CreateRefreshToken();

            var usr = new UserSummary(user.UserId, user.UserName, user.Email, user.RoleId, roleName);
            return new AuthResponse(token, exp, refresh, usr);
        }
    }
}
