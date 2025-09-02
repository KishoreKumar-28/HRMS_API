using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Auth
{
    public sealed record LoginRequest(string UserNameOrEmailOrEmpCode, string Password);

    public sealed record UserSummary(
        int UserId, string UserName, string Email, short? RoleId, string? RoleName
    );
    public sealed record AuthResponse(
        string AccessToken, DateTimeOffset ExpiresAt, string RefreshToken, UserSummary User
    );
}
