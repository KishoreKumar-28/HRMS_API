using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Utilities.Logging;

namespace HRMS_Worker.Services;

/// <summary>
/// Business logic for leave management background jobs.
/// Handles monthly accrual credits, yearly carry forward, and entitlement resets.
/// This service is specific to the worker context.
/// </summary>
public sealed class LeaveBackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public LeaveBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
    }

    /// <summary>
    /// Processes monthly accrual credits for all companies.
    /// </summary>
    public async Task ProcessMonthlyAccrualCreditsAsync(int year, short month, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var leaveBackgroundJobService = scope.ServiceProvider.GetRequiredService<ILeaveBackgroundJobService>();

        AppLogger.Info($"[LeaveBackground] Running monthly leave accrual credit for {month}/{year} (all companies)");
        
        try
        {
            await leaveBackgroundJobService.ProcessMonthlyAccrualCreditsAsync(year, month, companyId: null, ct);
            AppLogger.Info($"[LeaveBackground] Monthly accrual credit completed for {month}/{year}");
        }
        catch (Exception ex)
        {
            AppLogger.Error($"[LeaveBackground] Error processing monthly accrual credits for {month}/{year}", ex);
            throw;
        }
    }

    /// <summary>
    /// Processes yearly entitlement reset for all companies.
    /// </summary>
    public async Task ProcessYearlyEntitlementResetAsync(int year, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var leaveBackgroundJobService = scope.ServiceProvider.GetRequiredService<ILeaveBackgroundJobService>();

        AppLogger.Info($"[LeaveBackground] Running yearly entitlement reset for {year} (all companies)");
        
        try
        {
            await leaveBackgroundJobService.ProcessYearlyEntitlementResetAsync(year, companyId: null, ct);
            AppLogger.Info($"[LeaveBackground] Yearly entitlement reset completed for {year}");
        }
        catch (Exception ex)
        {
            AppLogger.Error($"[LeaveBackground] Error processing yearly entitlement reset for {year}", ex);
            throw;
        }
    }

    /// <summary>
    /// Processes yearly carry forward for all companies.
    /// </summary>
    public async Task ProcessYearlyCarryForwardAsync(int year, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var leaveBackgroundJobService = scope.ServiceProvider.GetRequiredService<ILeaveBackgroundJobService>();

        AppLogger.Info($"[LeaveBackground] Running yearly leave carry forward for {year} (all companies)");
        
        try
        {
            await leaveBackgroundJobService.ProcessYearlyCarryForwardAsync(year, companyId: null, ct);
            AppLogger.Info($"[LeaveBackground] Yearly carry forward completed for {year}");
        }
        catch (Exception ex)
        {
            AppLogger.Error($"[LeaveBackground] Error processing yearly carry forward for {year}", ex);
            throw;
        }
    }
}
