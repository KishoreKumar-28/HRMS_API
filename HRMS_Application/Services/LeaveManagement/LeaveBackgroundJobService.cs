using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.Shared;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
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
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly IMaritalDataService _maritalDataService;

        public LeaveBackgroundJobService(
            IUserManagementService userManagementService,
            ILeavePolicyService leavePolicyService,
            ILeaveEntitlementService leaveEntitlementService,
            ILeaveTypeService leaveTypeService,
            IMaritalDataService maritalDataService)
        {
            _userManagementService = userManagementService ?? throw new ArgumentNullException(nameof(userManagementService));
            _leavePolicyService = leavePolicyService ?? throw new ArgumentNullException(nameof(leavePolicyService));
            _leaveEntitlementService = leaveEntitlementService ?? throw new ArgumentNullException(nameof(leaveEntitlementService));
            _leaveTypeService = leaveTypeService ?? throw new ArgumentNullException(nameof(leaveTypeService));
            _maritalDataService = maritalDataService ?? throw new ArgumentNullException(nameof(maritalDataService));
        }

        /// <inheritdoc/>
        public async Task<int> RecalculateLeaveBalancesAsync(
            int year,
            Guid companyId,
            string? empCode,
            int? empId,
            string? leaveTypeCode,
            CancellationToken cancellationToken)
        {
            AppLogger.Info($"Manual trigger: Leave balance recalculation | Year={year} CompanyId={companyId} EmpId={empId?.ToString() ?? "(all)"} EmpCode={empCode ?? "(null)"} LeaveTypeCode={leaveTypeCode ?? "(null)"}");

            if (year < 2000 || year > 2100)
                throw new ArgumentOutOfRangeException(nameof(year), "Year must be between 2000 and 2100.");

            if (companyId == Guid.Empty)
                throw new ArgumentException("companyId is required", nameof(companyId));

            if (empId.HasValue && empId.Value <= 0)
                throw new ArgumentException("empId must be greater than zero when provided", nameof(empId));

            if (empId.HasValue && !string.IsNullOrWhiteSpace(empCode))
                throw new ArgumentException("Provide either empId or empCode (not both)", nameof(empId));

            int? leaveTypeId = null;
            if (!string.IsNullOrWhiteSpace(leaveTypeCode))
            {
                leaveTypeCode = leaveTypeCode.Trim();
                var leaveTypes = await _leaveTypeService.GetByCompanyIdAsync(companyId);
                var matched = leaveTypes.FirstOrDefault(x =>
                    string.Equals(x.ShortCode, leaveTypeCode, StringComparison.OrdinalIgnoreCase));

                if (matched == null || matched.LeaveTypeId <= 0)
                    throw new ArgumentException($"Invalid leaveTypeCode: '{leaveTypeCode}'.", nameof(leaveTypeCode));

                leaveTypeId = matched.LeaveTypeId;
            }

            // Get target employees scoped to company (optionally filtered)
            IEnumerable<UserDto> employees;
            if (empId.HasValue)
            {
                employees = await _userManagementService.GetUserListAsync(
                    companyId: companyId,
                    userId: empId.Value,
                    IsActive: true,
                    ct: cancellationToken);
            }
            else if (!string.IsNullOrWhiteSpace(empCode))
            {
                var list = await _userManagementService.GetUserListAsync(
                    companyId: companyId,
                    IsActive: true,
                    ct: cancellationToken);

                employees = list.Where(u => string.Equals(u.EmployeeCode, empCode, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                employees = await _userManagementService.GetUserListAsync(
                    companyId: companyId,
                    IsActive: true,
                    ct: cancellationToken);
            }

            var employeeIds = employees
                .Select(e => e.UserId)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (employeeIds.Count == 0)
            {
                AppLogger.Info("No employees found for leave balance recalculation.");
                return 0;
            }

            var processedEmployees = 0;

            foreach (var employeeId in employeeIds)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    AppLogger.Info($"Leave balance recalculation cancelled after processing {processedEmployees} employees.");
                    break;
                }

                try
                {
                    var entitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                        empId: employeeId,
                        leaveTypeId: leaveTypeId,
                        year: (short)year);

                    var entList = entitlements?.ToList() ?? new List<LeaveEntitlementDto>();
                    if (entList.Count == 0)
                        continue;

                    foreach (var entitlement in entList)
                    {
                        entitlement.EditedBy = 1;
                        entitlement.UpdatedAt = DateTime.UtcNow;
                        entitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(entitlement);
                        await _leaveEntitlementService.UpdateLeaveEntitlementAsync(entitlement);
                    }

                    processedEmployees++;
                }
                catch (Exception ex)
                {
                    AppLogger.Error(
                        $"Error recalculating balances for employee {employeeId}. ExceptionType={ex.GetType().FullName} Message={ex.Message}");
                }
            }

            AppLogger.Info($"Completed leave balance recalculation. Year={year} CompanyId={companyId} ProcessedEmployees={processedEmployees}");
            return processedEmployees;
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
                                entitlement.MonthAllocation = policy.MonthlyCredit;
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

                                    // Idempotency check: Skip if carry forward already processed for this year
                                    if (currentEntitlement != null && currentEntitlement.CarryForward.HasValue && currentEntitlement.CarryForward.Value > 0)
                                    {
                                        AppLogger.Info($"Carry forward already processed for EmpId={employee.UserId}, LeaveTypeId={policy.LeaveTypeId}, Year={year}. Skipping.");
                                        continue;
                                    }

                                    // Calculate carry forward expiry from January 1st of target year (not current date)
                                    DateTime? carryForwardExpiry = null;
                                    if (policy.CarryForwardExpiry.HasValue && policy.CarryForwardExpiry.Value > 0)
                                    {
                                        var yearStartDate = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                                        carryForwardExpiry = yearStartDate.AddDays((double)policy.CarryForwardExpiry.Value);
                                    }

                                    if (currentEntitlement != null)
                                    {
                                        // Set carry forward amount (not accumulate)
                                        currentEntitlement.CarryForward = unusedLeave;
                                        currentEntitlement.CarryForwardExpiry = carryForwardExpiry;
                                        currentEntitlement.IsCarryForwardExpired = false;
                                        currentEntitlement.EditedBy = 1; // System user ID
                                        currentEntitlement.UpdatedAt = DateTime.UtcNow;
                                        currentEntitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(currentEntitlement);

                                        await _leaveEntitlementService.UpdateLeaveEntitlementAsync(currentEntitlement);
                                        
                                        AppLogger.Info($"Updated carry forward for EmpId={employee.UserId}, LeaveTypeId={policy.LeaveTypeId}, " +
                                            $"Year={year}, CarryForward={unusedLeave}, Expiry={carryForwardExpiry?.ToString("yyyy-MM-dd")}");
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
                                            CarryForwardExpiry = carryForwardExpiry,
                                            IsCarryForwardExpired = false,
                                            TotalUsed = 0,
                                            Balance = unusedLeave,
                                            CreatedBy = 1, // System user ID
                                            CreatedAt = DateTime.UtcNow,
                                            IsActive = true
                                        };

                                        await _leaveEntitlementService.CreateLeaveEntitlementAsync(newEntitlement);
                                        
                                        AppLogger.Info($"Created new entitlement with carry forward for EmpId={employee.UserId}, LeaveTypeId={policy.LeaveTypeId}, " +
                                            $"Year={year}, CarryForward={unusedLeave}, Expiry={carryForwardExpiry?.ToString("yyyy-MM-dd")}");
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

        /// <inheritdoc/>
        public async Task ProcessYearlyEntitlementResetAsync(int year, Guid? companyId, CancellationToken cancellationToken)
        {
            var companyFilter = companyId.HasValue ? $" for Company {companyId.Value}" : " for all companies";
            AppLogger.Info($"Starting yearly entitlement reset processing for year {year}{companyFilter}");

            if (cancellationToken.IsCancellationRequested)
            {
                AppLogger.Info("Yearly entitlement reset processing cancelled.");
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
                    AppLogger.Info($"No active employees found for yearly entitlement reset{companyFilter}.");
                    return;
                }

                // Filter only active employees with employee type
                employees = employees.Where(e => e.IsActive == true && e.EmpTypeId.HasValue).ToList();

                int processedCount = 0;
                int skippedCount = 0;

                foreach (var employee in employees)
                {
                    if (cancellationToken.IsCancellationRequested)
                    {
                        AppLogger.Info($"Yearly entitlement reset cancelled after processing {processedCount} employees.");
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

                        // Determine the processing date (January 1st of the reset year)
                        var processingDate = new DateOnly(year, 1, 1);

                        // Only consider active policies effective at reset date
                        var applicablePolicies = leavePolicies.Where(p =>
                            p.IsActive &&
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

                        // Process each leave policy
                        foreach (var policy in applicablePolicies)
                        {
                            // Skip if the policy is for a different employee type
                            if (employee.EmpTypeId.HasValue && policy.EmpTypeId != employee.EmpTypeId.Value)
                                continue;

                            // Skip if the policy has gender restrictions and doesn't match the employee's gender
                            if (!string.IsNullOrEmpty(policy.Gender) && policy.Gender != employee.Gender)
                                continue;

                            // Skip if the policy has marital status restrictions and doesn't match the employee's marital status
                            var maritalStatusList = policy.MaritalStatusIds;
                            if (maritalStatusList != null && maritalStatusList.Count > 0)
                            {
                                // Get employee's marital status
                                var maritalStatusData = await _maritalDataService.GetMaritalDataListAsync(userId: employee.UserId);
                                var maritalData = maritalStatusData?.FirstOrDefault();
                                
                                if (maritalData == null || !maritalStatusList.Contains(maritalData.MaritalStatusId))
                                    continue;
                            }

                            // Check if entitlement already exists for this year (idempotency check)
                            var existingEntitlement = currentEntitlements?.FirstOrDefault(e =>
                                e.LeaveTypeId == policy.LeaveTypeId &&
                                e.Year == (short)year);

                            if (existingEntitlement != null && existingEntitlement.TotalAllocated > 0)
                            {
                                // Already reset for this year, skip to prevent double resetting
                                AppLogger.Info($"Entitlement already reset for EmpId={employee.UserId}, LeaveTypeId={policy.LeaveTypeId}, Year={year}. Skipping.");
                                skippedCount++;
                                continue;
                            }

                            // Calculate fresh allocation
                            // For monthly credit policies, only allocate for the first month (January)
                            // ProcessMonthlyAccrualCreditsAsync will credit subsequent months
                            decimal freshAllocation;
                            if (policy.IsMonthlyCredit && policy.MonthlyCredit.HasValue)
                            {
                                // For monthly accrual, start with 1 month's credit (January)
                                freshAllocation = policy.MonthlyCredit.Value;
                            }
                            else
                            {
                                // For non-monthly policies, allocate the full yearly limit
                                freshAllocation = policy.YearlyLeaveLimit;
                            }

                            // Get previous year's entitlement for carry forward calculation
                            int previousYear = year - 1;
                            var previousEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(
                                empId: employee.UserId,
                                leaveTypeId: policy.LeaveTypeId,
                                year: (short)previousYear);

                            var previousEntitlement = previousEntitlements?.FirstOrDefault();

                            // Calculate carry forward based on policy
                            decimal carryForwardAmount = 0;
                            DateTime? carryForwardExpiry = null;

                            if (previousEntitlement != null && policy.CarryForwardType == LeaveConstants.ToCarryForwardDisplayText(LeaveConstants.CarryForward_Yearly))
                            {
                                // Calculate unused leave from previous year
                                decimal unusedLeave = Math.Max(0, previousEntitlement.Balance);

                                // Use the full unused leave for carry forward
                                carryForwardAmount = unusedLeave;

                                // Set carry forward expiry if specified in policy
                                if (policy.CarryForwardExpiry.HasValue && policy.CarryForwardExpiry.Value > 0)
                                {
                                    carryForwardExpiry = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                                        .AddDays((double)policy.CarryForwardExpiry.Value);
                                }
                            }

                            // Calculate expiry date for new allocation
                            DateTime? expiresOn = CalculateExpiryDateForYear(policy, year);

                            if (existingEntitlement != null)
                            {
                                // Update existing entitlement with fresh allocation
                                existingEntitlement.TotalAllocated = freshAllocation;
                                existingEntitlement.CarryForward = carryForwardAmount;
                                existingEntitlement.CarryForwardExpiry = carryForwardExpiry;
                                existingEntitlement.MonthAllocation = policy.IsMonthlyCredit ? policy.MonthlyCredit : null;
                                existingEntitlement.LastCreditedMonth = policy.IsMonthlyCredit ? (short)1 : (short)0;
                                existingEntitlement.TotalUsed = 0.0m;
                                existingEntitlement.IsExpired = false;
                                existingEntitlement.IsCarryForwardExpired = false;
                                existingEntitlement.ExpiresOn = expiresOn;
                                existingEntitlement.EditedBy = 1; // System user ID
                                existingEntitlement.UpdatedAt = DateTime.UtcNow;
                                existingEntitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(existingEntitlement);

                                await _leaveEntitlementService.UpdateLeaveEntitlementAsync(existingEntitlement);
                                employeeUpdated = true;

                                AppLogger.Info($"Reset entitlement for EmpId={employee.UserId}, LeaveTypeId={policy.LeaveTypeId}, " +
                                    $"Year={year}, Allocated={freshAllocation}, CarryForward={carryForwardAmount}");
                            }
                            else
                            {
                                // Create new entitlement for this year
                                var newEntitlement = new LeaveEntitlementDto
                                {
                                    EmpId = employee.UserId,
                                    EmpTypeId = employee.EmpTypeId.Value,
                                    LeaveTypeId = policy.LeaveTypeId,
                                    Year = (short)year,
                                    TotalAllocated = freshAllocation,
                                    CarryForward = carryForwardAmount,
                                    CarryForwardExpiry = carryForwardExpiry,
                                    MonthAllocation = policy.IsMonthlyCredit ? policy.MonthlyCredit : null,
                                    LastCreditedMonth = policy.IsMonthlyCredit ? (short)1 : (short)0,
                                    TotalUsed = 0.0m,
                                    IsExpired = false,
                                    IsCarryForwardExpired = false,
                                    ExpiresOn = expiresOn,
                                    CreatedBy = 1, // System user ID
                                    CreatedAt = DateTime.UtcNow,
                                    IsActive = true
                                };

                                newEntitlement.Balance = await _leaveEntitlementService.GetLeaveBalance(newEntitlement);

                                await _leaveEntitlementService.CreateLeaveEntitlementAsync(newEntitlement);
                                employeeUpdated = true;

                                AppLogger.Info($"Created new entitlement for EmpId={employee.UserId}, LeaveTypeId={policy.LeaveTypeId}, " +
                                    $"Year={year}, Allocated={freshAllocation}, CarryForward={carryForwardAmount}");
                            }
                        }

                        if (employeeUpdated)
                            processedCount++;
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"Error processing yearly entitlement reset for employee {employee.UserId}: {ex.Message}", ex);
                        // Continue processing other employees
                    }
                }

                AppLogger.Info($"Completed yearly entitlement reset for year {year}{companyFilter}. " +
                    $"Processed: {processedCount} employees, Skipped: {skippedCount} (already reset).");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in ProcessYearlyEntitlementResetAsync for year {year}{companyFilter}: {ex.Message}", ex);
                throw;
            }
        }

        /// <inheritdoc/>
        public async Task<int> TriggerYearlyEntitlementResetAsync(int year, Guid? companyId, CancellationToken cancellationToken)
        {
            var companyFilter = companyId.HasValue ? $" for Company {companyId.Value}" : " for all companies";
            AppLogger.Info($"Manual trigger: Yearly entitlement reset for year {year}{companyFilter}");

            try
            {
                await ProcessYearlyEntitlementResetAsync(year, companyId, cancellationToken);

                // Return count of employees processed
                var employees = await _userManagementService.GetUserListAsync(
                    companyId: companyId,
                    IsActive: true,
                    ct: cancellationToken);
                return employees.Count(e => e.IsActive == true && e.EmpTypeId.HasValue);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"Error in TriggerYearlyEntitlementResetAsync{companyFilter}: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Calculates the expiry date for leave entitlement for a specific year based on policy settings.
        /// </summary>
        /// <param name="policy">The leave policy.</param>
        /// <param name="year">The year for which to calculate expiry.</param>
        /// <returns>The expiry date or null if never expires.</returns>
        private DateTime? CalculateExpiryDateForYear(LeavePolicyDto policy, int year)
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
                return new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                    .AddDays(policy.ExpiryPeriod.Value)
                    .Date.AddHours(23).AddMinutes(59).AddSeconds(59);
            }

            if (policy.ExpiryType == LeaveConstants.ToLeaveExpiryDisplayText(LeaveConstants.LeaveExpiry_EndOfYear))
            {
                return new DateTime(year, 12, 31, 23, 59, 59, DateTimeKind.Utc);
            }

            return null;
        }
    }
}
