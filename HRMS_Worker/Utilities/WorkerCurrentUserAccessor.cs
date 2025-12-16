using HRMS_Domain.Configuration;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HRMS_Worker.Utilities;

/// <summary>
/// Worker-specific implementation of current user accessor.
/// Provides system/service account context for background workers.
/// Unlike the API version, this does not depend on HTTP context.
/// </summary>
public sealed class WorkerCurrentUserAccessor
{
    private readonly HRMSDbContext _db;
    private readonly PermissionSettings _options;
    private readonly IConfiguration _configuration;

    public WorkerCurrentUserAccessor(
        HRMSDbContext db,
        IOptions<PermissionSettings> options,
        IConfiguration configuration)
    {
        _db = db;
        _options = options.Value;
        _configuration = configuration;
    }

    /// <summary>
    /// Gets the system user ID configured for worker operations.
    /// Returns a default system account ID if not configured.
    /// </summary>
    public int UserIdInt()
    {
        var systemUserId = _configuration.GetValue<int?>("WorkerService:SystemUserId");
        return systemUserId ?? 1; // Default to admin/system account
    }

    /// <summary>
    /// Checks if a user has the specified permission.
    /// Used for permission-based operations in worker context.
    /// </summary>
    public async Task<bool> HasPermissionAsync(int userId, string requiredPermission, CancellationToken ct = default)
    {
        // Check if user is Super Admin first
        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId, ct);
        if (user?.Role?.RoleName == "Super Admin")
            return true;

        var query = from ur in _db.Users
                    join rp in _db.RolePermissions on ur.RoleId equals rp.RoleId
                    join p in _db.Permissions on rp.PermissionId equals p.PermissionId
                    where ur.UserId == userId && p.IsActive && rp.IsActive
                    select p.PermissionName;

        var permissions = await query.Distinct().ToListAsync(ct);
        return permissions.Contains(requiredPermission, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gets all user IDs reporting to a specific manager.
    /// </summary>
    public async Task<List<int>> GetReportingTeamUserIdsAsync(int managerUserId, CancellationToken cancellationToken)
    {
        return await _db.Users
            .Where(u => u.ReportingTo == managerUserId)
            .Select(u => u.UserId)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets all HR user IDs for a specific company based on permissions.
    /// </summary>
    public async Task<List<int>> GetHrUserIdsAsync(Guid companyId, CancellationToken ct = default)
    {
        var users = await _db.Users
            .Where(u => u.CompanyId == companyId && u.IsActive == true)
            .Select(u => u.UserId)
            .ToListAsync(ct);

        var hrUserIds = new List<int>();

        foreach (var userId in users)
        {
            var hasPermission = await HasPermissionAsync(userId, _options.UserManagement.ManageHr);
            if (hasPermission)
                hrUserIds.Add(userId);
        }

        return hrUserIds;
    }

    /// <summary>
    /// Gets email configuration for a specific module and sub-module.
    /// </summary>
    public async Task<EmailConfiguration?> GetEmailConfigurationAsync(
        Guid companyId,
        short? branchId,
        string module,
        string subModule,
        CancellationToken ct)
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

    /// <summary>
    /// Gets notification configuration for a specific company and module.
    /// </summary>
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

    /// <summary>
    /// Gets notification configuration by company and module.
    /// Alias method for compatibility with existing code.
    /// </summary>
    public async Task<HRMS_Domain.Models.Entity.NotificationConfiguration?> GetByCompanyModuleAsync(
        Guid companyId,
        int? branchId,
        string moduleName,
        string? subModuleName,
        CancellationToken cancellationToken = default)
    {
        return await GetNotificationConfigurationAsync(companyId, branchId, moduleName, subModuleName, cancellationToken);
    }
}
