using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.Auth
{
    public sealed record LoginRequest(string UserNameOrEmailOrEmpCode, string Password, bool IsTempUser);

    public sealed record UserSummary(int UserId, string UserName, string Email, short? RoleId, string? RoleName);

    public sealed record AuthResponse(string AccessToken, DateTimeOffset ExpiresAt, string RefreshToken, DateTimeOffset RefreshExpiresAt, bool IsFirstLogin);
    public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
    public sealed record RevokeRequest(string? refreshToken);
    public sealed record RefreshRequest(string? refreshToken);
    public sealed class ForgotPasswordRequest
    {
        public string UserNameOrEmailOrEmpCode { get; set; } = null!;
    }

    public sealed class ResetPasswordRequest
    {
        public string Token { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }
    public record PermissionDto(int PermissionId, string PermissionName, string? Description, bool IsActive);
    public record PermissionCreateDto(string PermissionName, string? Description);
    public record PermissionUpdateDto(int PermissionId, string PermissionName, string? Description, bool IsActive);

    public record RolePermissionDto(int RolePermissionId, int RoleId, string RoleName, int PermissionId, string PermissionName, string PermissionDesc, bool IsActive);
    public record RolePermissionAssignDto(short RoleId, List<int> PermissionIds);
    public sealed record UserBasicDto(int UserId, string? UserName, string? EmployeeCode, string? Department, string? Division, DateOnly? JoiningDate, Guid companyId, short? branchId);

}
