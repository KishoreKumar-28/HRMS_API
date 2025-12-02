using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.Logging;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <summary>
    /// Service implementation for managing leave background job operations.
    /// Handles monthly accrual credits and yearly carry forward processes.
    /// </summary>
    public class LeaveBackgroundJobService : ILeaveBackgroundJobService
    {
        private readonly IUserManagementService _userManagementService;
        private readonly ILeavePolicyService _leavePolicyService;
        private readonly ILeaveEntitlementService _leaveEntitlementService;

        public LeaveBackgroundJobService(
            IUserManagementService userManagementService,
            ILeavePolicyService leavePolicyService,
            ILeaveEntitlementService leaveEntitlementService)
        {
            _userManagementService = userManagementService ?? throw new ArgumentNullException(nameof(userManagementService));
            _leavePolicyService = leavePolicyService ?? throw new ArgumentNullException(nameof(leavePolicyService));
            _leaveEntitlementService = leaveEntitlementService ?? throw new ArgumentNullException(nameof(leaveEntitlementService));
        }

        /// <inheritdoc/>
        public async Task ProcessMonthlyAccrualCreditsAsync(int year, short month, Guid? companyId, CancellationToken cancellationToken)
        {
            var companyFilter = companyId.HasValue ? $" for Company {companyId.Value}" : " for all companies";
            AppLogger.Info($"Starting monthly leave accrual credit processing for {month}/{year}{companyFilter}");

            if (cancellationToken.IsCancellationRequested)
            {
                AppLogger.Info("Monthly accrual credit processing cancelled.");
                return;
            }

            try
            {
                // Get all active employees, optionally filtered by company
                var employees = await _userManagementService.GetUserListAsync(
                    companyId: companyId, 
                    IsActive: true, 
                    ct: cancellationToken);
                    
                if (!employees.Any())
                {
                    AppLogger.Info($"No active employees found for monthly accrual credit processing{companyFilter}.");
                    return;
                }

                // Filter only active employees with employee type
                employees = employees.Where(e => e.IsActive == true && e.EmpTypeId.HasValue).ToList();

                int processedCount = 0;

                foreach (var employee in employees)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        AppLogger.Info($"Monthly accrual credit processing cancelled after processing {processedCount} employees.");
                        break;
                    }

                    // Skip employees without an employee type
                    if (!employee.EmpTypeId.HasValue)
                        continue;

                    try
                    {
                        // Get leave policies for this employee type including grade filter
                        var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(
                            companyId: employee.CompanyId,
                            branchId: employee.BranchId,
                            empTypeId: employee.EmpTypeId.Value,
                            leaveTypeId: null,
                            gradeId: employee.GradeId);

                        if (leavePolicies == null || !leavePolicies.Any())
                            continue;

                        // Determine the processing date (1st of the month being processed)
                        var processingDate = new DateOnly(year, month, 1);
                        
                        // Only consider active policies with monthly credit enabled
                        // Policy must be effective during the month being processed
                        var applicablePolicies = leavePolicies.Where(p =>
                            p.IsActive &&
                            p.IsMonthlyCredit &&
                            p.MonthlyCredit.HasValue &&
                            p.MonthlyCredit.Value > 0 &&
                            p.EffectiveFrom <= processingDate &&
                            (p.EffectiveTo ?? DateOnly.MaxValue) >= processingDate)
                            .ToList();

                        if (!applicablePolicies.Any())
                            continue;

                        // Get current year entitlements for this employee
                        var currentEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                            empId: employee.UserId,
                            year: (short)year);

                        bool employeeUpdated = false;

                        // Process each leave policy that has monthly credit
                        foreach (var policy in applicablePolicies)
                        {
                            // Find the entitlement for this leave type
                            var entitlement = currentEntitlements?.FirstOrDefault(e =>
                                e.LeaveTypeId == policy.LeaveTypeId &&
                                e.Year == (short)year);

                            // Check if the credit for this month has already been applied
                            if (entitlement?.LastCreditedMonth >= month && entitlement.Year == (short)year)
                            {
                                // Already credited for this month, skip
                                continue;
                            }

                            if (entitlement == null)
                            {
                                // Create new entitlement if none exists for this year
                                entitlement = new LeaveEntitlementDto
                                {
                                    EmpId = employee.UserId,
                                    EmpTypeId = employee.EmpTypeId.Value,
                                    LeaveTypeId = policy.LeaveTypeId,
                                    Year = (short)year,
                                    TotalAllocated = policy.MonthlyCredit ?? 0.0m,
                                    MonthAllocation = policy.MonthlyCredit,
                                    LastCreditedMonth = month,
                                    TotalUsed = 0.0m,
                                    Balance = policy.MonthlyCredit ?? 0.0m,
                                    IsExpired = false,
                                    ExpiresOn = CalculateExpiryDate(policy),
                                    IsCarryForwardExpired = null,
                                    CarryForward = null,
                                    CarryForwardExpiry = null,
                                    CreatedBy = 1, // System user ID
                                    CreatedAt = DateTime.UtcNow,
                                    IsActive = true
                                };

                                await _leaveEntitlementService.CreateLeaveEntitlementAsync(entitlement);
                                employeeUpdated = true;
                            }
                            else
                            {
                                // Update existing entitlement
                                entitlement.TotalAllocated += policy.MonthlyCredit ?? 0.0m;
                                entitlement.MonthAllocation = (entitlement.MonthAllocation ?? 0.0m) + (policy.MonthlyCredit ?? 0.0m);
                                entitlement.LastCreditedMonth = month;
                                entitlement.EditedBy = 1; // System user ID
                                entitlement.UpdatedAt = DateTime.UtcNow;
                                entitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(entitlement);

                                await _leaveEntitlementService.UpdateLeaveEntitlementAsync(entitlement);
                                employeeUpdated = true;
                            }
                        }

                        if (employeeUpdated)
                            processedCount++;
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"Error processing monthly accrual credits for employee {employee.UserId}: {ex.Message}", ex);
                        // Continue processing other employees
                    }
                }

                AppLogger.Info($"Completed monthly leave accrual credit processing for {month}/{year}{companyFilter}. Processed {processedCount} employees.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ProcessMonthlyAccrualCreditsAsync for {month}/{year}{companyFilter}: {ex.Message}", ex);
                throw;
            }
        }

        /// <inheritdoc/>
        public async Task ProcessYearlyCarryForwardAsync(int year, Guid? companyId, CancellationToken cancellationToken)
        {
            var companyFilter = companyId.HasValue ? $" for Company {companyId.Value}" : " for all companies";
            AppLogger.Info($"Starting yearly leave carry forward processing for year {year}{companyFilter}");

            if (cancellationToken.IsCancellationRequested)
            {
                AppLogger.Info("Yearly carry forward processing cancelled.");
                return;
            }

            try
            {
                int previousYear = year - 1;

                // Get all active employees, optionally filtered by company
                var employees = await _userManagementService.GetUserListAsync(
                    companyId: companyId,
                    IsActive: true, 
                    ct: cancellationToken);
                    
                if (!employees.Any())
                {
                    AppLogger.Info($"No active employees found for yearly carry forward processing{companyFilter}.");
                    return;
                }

                int processedCount = 0;

                foreach (var employee in employees)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        AppLogger.Info($"Yearly carry forward processing cancelled after processing {processedCount} employees.");
                        break;
                    }

                    // Skip employees without an employee type
                    if (!employee.EmpTypeId.HasValue)
                        continue;

                    try
                    {
                        // Get leave policies for this employee type
                        var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(
                            companyId: employee.CompanyId,
                            branchId: employee.BranchId,
                            empTypeId: employee.EmpTypeId.Value,
                            leaveTypeId: null,
                            gradeId: employee.GradeId);

                        if (leavePolicies == null || !leavePolicies.Any())
                            continue;

                        // Determine the processing date (December 31st of the previous year or January 1st of current year)
                        var processingDate = new DateOnly(year, 1, 1);

                        // Process each leave policy that allows yearly carry forward and is effective
                        var applicablePolicies = leavePolicies.Where(p =>
                            p.IsActive &&
                            p.CarryForwardType == LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_Yearly) &&
                            p.EffectiveFrom <= processingDate &&
                            (p.EffectiveTo ?? DateOnly.MaxValue) >= processingDate)
                            .ToList();

                        foreach (var policy in applicablePolicies)
                        {
                            // Get previous year's entitlement
                            var previousEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                                empId: employee.UserId,
                                leaveTypeId: policy.LeaveTypeId,
                                year: (short)previousYear);

                            var previousEntitlement = previousEntitlements?.FirstOrDefault();

                            // If there's a previous year entitlement
                            if (previousEntitlement != null)
                            {
                                // Calculate unused leave that can be carried forward
                                decimal unusedLeave = Math.Max(0, previousEntitlement.Balance);

                                // If there's leave to carry forward
                                if (unusedLeave > 0)
                                {
                                    // Get current year's entitlement
                                    var currentEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                                        empId: employee.UserId,
                                        leaveTypeId: policy.LeaveTypeId,
                                        year: (short)year);

                                    var currentEntitlement = currentEntitlements?.FirstOrDefault();

                                    if (currentEntitlement != null)
                                    {
                                        // Add carried forward amount to current year's entitlement
                                        currentEntitlement.CarryForward = (currentEntitlement.CarryForward ?? 0) + unusedLeave;

                                        // Set carry forward expiry if specified in policy
                                        if (policy.CarryForwardExpiry.HasValue)
                                        {
                                            currentEntitlement.CarryForwardExpiry = DateTime.UtcNow.AddDays((double)policy.CarryForwardExpiry.Value);
                                        }

                                        currentEntitlement.EditedBy = 1; // System user ID
                                        currentEntitlement.UpdatedAt = DateTime.UtcNow;
                                        currentEntitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(currentEntitlement);

                                        await _leaveEntitlementService.UpdateLeaveEntitlementAsync(currentEntitlement);
                                    }
                                    else
                                    {
                                        // Create new entitlement for current year with carry forward
                                        var newEntitlement = new LeaveEntitlementDto
                                        {
                                            EmpId = employee.UserId,
                                            EmpTypeId = employee.EmpTypeId.Value,
                                            LeaveTypeId = policy.LeaveTypeId,
                                            Year = (short)year,
                                            TotalAllocated = 0,
                                            CarryForward = unusedLeave,
                                            CarryForwardExpiry = policy.CarryForwardExpiry.HasValue
                                                ? DateTime.UtcNow.AddDays((double)policy.CarryForwardExpiry.Value)
                                                : null,
                                            TotalUsed = 0,
                                            Balance = unusedLeave,
                                            CreatedBy = 1, // System user ID
                                            CreatedAt = DateTime.UtcNow,
                                            IsActive = true
                                        };

                                        await _leaveEntitlementService.CreateLeaveEntitlementAsync(newEntitlement);
                                    }

                                    processedCount++;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"Error processing yearly carry forward for employee {employee.UserId}: {ex.Message}", ex);
                        // Continue processing other employees
                    }
                }

                AppLogger.Info($"Completed yearly leave carry forward processing for year {year}{companyFilter}. Processed {processedCount} employees.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ProcessYearlyCarryForwardAsync for year {year}{companyFilter}: {ex.Message}", ex);
                throw;
            }
        }

        /// <inheritdoc/>
        public async Task<int> TriggerMonthlyAccrualCreditsAsync(int year, short month, Guid? companyId, CancellationToken cancellationToken)
        {
            var companyFilter = companyId.HasValue ? $" for Company {companyId.Value}" : " for all companies";
            AppLogger.Info($"Manual trigger: Monthly accrual credits for {month}/{year}{companyFilter}");

            try
            {
                await ProcessMonthlyAccrualCreditsAsync(year, month, companyId, cancellationToken);

                // Return count of employees processed
                var employees = await _userManagementService.GetUserListAsync(
                    companyId: companyId,
                    IsActive: true, 
                    ct: cancellationToken);
                return employees.Count(e => e.IsActive == true && e.EmpTypeId.HasValue);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TriggerMonthlyAccrualCreditsAsync{companyFilter}: {ex.Message}", ex);
                throw;
            }
        }

        /// <inheritdoc/>
        public async Task<int> TriggerYearlyCarryForwardAsync(int year, Guid? companyId, CancellationToken cancellationToken)
        {
            var companyFilter = companyId.HasValue ? $" for Company {companyId.Value}" : " for all companies";
            AppLogger.Info($"Manual trigger: Yearly carry forward for year {year}{companyFilter}");

            try
            {
                await ProcessYearlyCarryForwardAsync(year, companyId, cancellationToken);

                // Return count of employees processed
                var employees = await _userManagementService.GetUserListAsync(
                    companyId: companyId,
                    IsActive: true, 
                    ct: cancellationToken);
                return employees.Count(e => e.IsActive == true && e.EmpTypeId.HasValue);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TriggerYearlyCarryForwardAsync{companyFilter}: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Calculates the expiry date for leave entitlement based on policy settings.
        /// </summary>
        /// <param name="policy">The leave policy.</param>
        /// <returns>The expiry date or null if never expires.</returns>
        private DateTime? CalculateExpiryDate(LeavePolicyDto policy)
        {
            if (policy.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_Never))
            {
                return null;
            }

            if (!policy.ExpiryPeriod.HasValue || policy.ExpiryPeriod.Value <= 0)
            {
                return null;
            }

            if (policy.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_InDays))
            {
                return DateTime.UtcNow.AddDays(policy.ExpiryPeriod.Value).Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            if (policy.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_EndOfYear))
            {
                return new DateTime(DateTime.UtcNow.Year, 12, 31, 23, 59, 59, DateTimeKind.Utc);
            }

            return null;
        }
    }
}
