using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.JWT;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Mail;
using System.Globalization;
using System.Net;
using System.Security.Claims;

namespace HRMS_Domain.Utilities.JWT
{
    public sealed class CurrentUserAccessor
    {
        private readonly IHttpContextAccessor _http;
        private readonly HRMSDbContext _db;
        private readonly PermissionSettings _options;

        public CurrentUserAccessor(IHttpContextAccessor http, HRMSDbContext db, IOptions<PermissionSettings> options)
        {
            _http = http;
            _db = db;
            _options = options.Value;
        }

        public ClaimsPrincipal? User => _http.HttpContext?.User;

        public string? UserId =>
            User?.FindFirst(JwtClaims.UserId)?.Value
            ?? User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public string? UserName =>
            User?.FindFirst(JwtClaims.UserName)?.Value
            ?? User?.Identity?.Name;
        public string? EmpCode =>
            User?.FindFirst(JwtClaims.EmpCode)?.Value;
        public string? Email =>
            User?.FindFirst(JwtClaims.Email)?.Value;

        public IEnumerable<string> Roles =>
            User?.FindAll(ClaimTypes.Role).Select(c => c.Value) ?? Enumerable.Empty<string>();

        public int UserIdInt()
        {
            if (string.IsNullOrWhiteSpace(UserId))
                throw new UnauthorizedAccessException("UserId claim missing.");

            if (int.TryParse(UserId, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                return id;

            throw new UnauthorizedAccessException("UserId claim is not a valid Int32.");
        }

        public Guid CompanyId()
        {
            var cid = User?.FindFirst(JwtClaims.CompanyId)?.Value;
            if (string.IsNullOrWhiteSpace(cid))
                throw new UnauthorizedAccessException("CompanyId claim missing.");

            if (Guid.TryParse(cid, out var guid))
                return guid;

            throw new UnauthorizedAccessException("CompanyId claim is not a valid Guid.");
        }

        public int BranchId()
        {
            var bid = User?.FindFirst(JwtClaims.BranchId)?.Value;
            if (string.IsNullOrWhiteSpace(bid))
                throw new UnauthorizedAccessException("BranchId claim missing.");

            if (int.TryParse(bid, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                return id;

            throw new UnauthorizedAccessException("BranchId claim is not a valid Int32.");
        }

        public int? DepartmentId()
        {
            var dep = User?.FindFirst(JwtClaims.DepartmentId)?.Value;
            if (string.IsNullOrWhiteSpace(dep)) return null;

            return int.TryParse(dep, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) ? id : null;
        }

        public int? DesignationId()
        {
            var des = User?.FindFirst(JwtClaims.DesignationId)?.Value;
            if (string.IsNullOrWhiteSpace(des)) return null;

            return int.TryParse(des, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) ? id : null;
        }

        public int? ReportingToId()
        {
            var rep = User?.FindFirst(JwtClaims.ReportingToId)?.Value;
            if (string.IsNullOrWhiteSpace(rep)) return null;

            return int.TryParse(rep, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) ? id : null;
        }
        public async Task<bool> HasPermissionAsync(int userId, string requiredPermission, CancellationToken ct = default)
        {
            if (Roles.Contains("Super Admin"))
                return true;

            var query = from ur in _db.Users
                        join rp in _db.RolePermissions on ur.RoleId equals rp.RoleId
                        join p in _db.Permissions on rp.PermissionId equals p.PermissionId
                        where ur.UserId == userId && p.IsActive && rp.IsActive
                        select p.PermissionName;

            var permissions = await query.Distinct().ToListAsync(ct);
            return permissions.Contains(requiredPermission, StringComparer.OrdinalIgnoreCase);
        }

        public async Task<List<int>> GetReportingTeamUserIdsAsync(int managerUserId, CancellationToken cancellationToken)
        {
            return await _db.Users
                .Where(u => u.ReportingTo == managerUserId)
                .Select(u => u.UserId)
                .ToListAsync(cancellationToken);
        }

        public string? CompanyName => User?.FindFirst(JwtClaims.CompanyName)?.Value;
        public string? BranchName => User?.FindFirst(JwtClaims.BranchName)?.Value;
        public string? EmpType => User?.FindFirst(JwtClaims.EmployeeType)?.Value;
        public IPAddress? IpAddress => _http.HttpContext?.Connection?.RemoteIpAddress;
        public string UserAgent => _http.HttpContext?.Request?.Headers["User-Agent"].ToString() ?? "unknown";

        public async Task<List<int>> GetHrUserIdsAsync(Guid companyId, CancellationToken ct = default)
        {
            // Get all active users of the company  
            var users = await _db.Users
                .Where(u => u.CompanyId == companyId && u.IsActive == true)
                .Select(u => u.UserId)
                .ToListAsync(ct);

            var hrUserIds = new List<int>();

            foreach (var userId in users)
            {
                // Check permission dynamically — no hardcoded role names  
                var hasPermission = await HasPermissionAsync(userId, _options.UserManagement.ManageHr);

                if (hasPermission)
                    hrUserIds.Add(userId);
            }

            return hrUserIds;
        }
        public bool IsSuperAdmin()
        {
            if (Roles.Contains("Super Admin"))
                return true;
            else
                return false;
        }
        public async Task<EmailConfiguration?> GetEmailConfigurationAsync(string module, string subModule, CancellationToken ct)
        {
            var companyId = CompanyId();
            short? branchId = (short)BranchId();

            var query = _db.EmailConfigurations
                .AsNoTracking()
                .Where(x =>
                    x.CompanyId == companyId &&
                    x.ModuleName == module &&
                    x.SubModuleName == subModule &&
                    x.IsActive);

            if (branchId.HasValue && branchId.Value > 0)
                query = query.Where(x => x.BranchId == branchId.Value);
            else
                query = query.Where(x => x.BranchId == null); 

            var config = await query.FirstOrDefaultAsync(ct);

            if (config == null)
                AppLogger.Warn($"[EmailConfig] No configuration found for Company={companyId}, Branch={branchId ?? 0}, Module={module}, SubModule={subModule}");

            return config;
        }
        public async Task<EmailConfiguration?> GetEmailConfigurationAsync(Guid companyId, short? branchId, string module, string subModule, CancellationToken ct)
        {
            return await _db.EmailConfigurations
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    (x.BranchId == branchId || branchId == null) &&
                    x.ModuleName == module &&
                    x.SubModuleName == subModule &&
                    x.IsActive,
                    ct);
        }
        public async Task<HRMS_Domain.Models.Entity.NotificationConfiguration?> GetNotificationConfigurationAsync(
          Guid companyId,
          int? branchId,
          string moduleName,
          string? subModuleName,
          CancellationToken cancellationToken = default)
        {
            var query = _db.NotificationConfigurations
                .Where(x => x.CompanyId == companyId
                            && x.ModuleName == moduleName
                            && x.IsActive == true)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(subModuleName))
                query = query.Where(x => x.SubModuleName == subModuleName);
            if (branchId.HasValue)
                query = query.Where(x => x.BranchId == branchId.Value || x.BranchId == null);
            return await query
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<HRMS_Domain.Models.Entity.NotificationConfiguration?> GetNotificationConfigurationAsync(
          string moduleName,
          string? subModuleName,
          CancellationToken cancellationToken = default)
        {
            var companyId = CompanyId();
            short? branchId = (short)BranchId();

            var query = _db.NotificationConfigurations
                .Where(x => x.CompanyId == companyId
                            && x.ModuleName == moduleName
                            && x.IsActive == true)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(subModuleName))
                query = query.Where(x => x.SubModuleName == subModuleName);
            if (branchId.HasValue)
                query = query.Where(x => x.BranchId == branchId.Value || x.BranchId == null);
            return await query
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<HRMS_Domain.Models.Entity.NotificationConfiguration?> GetByCompanyModuleAsync(
   Guid companyId,
   int? branchId,
   string moduleName,
   string? subModuleName,
   CancellationToken cancellationToken = default)
        {
            var query = _db.NotificationConfigurations
                .Where(x => x.CompanyId == companyId
                            && x.ModuleName == moduleName
                            && x.IsActive == true)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(subModuleName))
                query = query.Where(x => x.SubModuleName == subModuleName);

            if (branchId.HasValue)
                query = query.Where(x => x.BranchId == branchId.Value || x.BranchId == null);

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);
        }
        public async Task<CompanyConfig?> GetCompanyConfigAsync(
    CancellationToken ct = default)
        {
            var companyId = CompanyId();
            if(companyId == Guid.Empty)
                throw new UnauthorizedAccessException("CompanyId claim missing.");

            var config = await _db.CompanyConfigs
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.CompanyId == companyId && x.IsActive,
                    ct);

            if (config == null)
                AppLogger.Warn($"[CompanyConfig] Missing config for Company={companyId}");

            return config;
        }
        public async Task<AttendanceSource> GetAttendanceSourceAsync(
    CancellationToken ct = default)
        {
            var config = await GetCompanyConfigAsync(ct);

            // Safe default for existing companies
            if (config == null || config.AttendanceSource <= 0)
                return AttendanceSource.Hybrid;

            return (AttendanceSource)config.AttendanceSource;
        }
        public async Task EnsureWebPunchAllowedAsync(CancellationToken ct = default)
        {
            var source = await GetAttendanceSourceAsync(ct);

            if (source == AttendanceSource.BiometricOnly)
                throw new InvalidOperationException(
                    "Web attendance is disabled for your company. Please use biometric device.");
        }

    }
}
