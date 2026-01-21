namespace HRMS_Application.Interfaces.LeaveManagement
{
    /// <summary>
    /// Service interface for managing leave background job operations such as monthly credits and yearly carry forward.
    /// </summary>
    public interface ILeaveBackgroundJobService
    {
        /// <summary>
        /// Processes monthly leave credits for all eligible employees based on leave policies.
        /// The system credits monthly leave entitlements to eligible employees on the scheduled cycle date
        /// (e.g., 1st of each month or policy-configured date) by LeavePolicy Config for the employeetype,
        /// employeeGrade, leavetypeId by the CompanyId.
        /// </summary>
        /// <param name="year">The year to process credits for.</param>
        /// <param name="month">The month to process credits for.</param>
        /// <param name="companyId">Optional company ID to filter processing. If null, processes all companies.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ProcessMonthlyAccrualCreditsAsync(int year, short month, Guid? companyId, CancellationToken cancellationToken);

        /// <summary>
        /// Processes yearly leave carry forward for all eligible employees based on leave policies.
        /// Handles the carry forward of unused leave balances from the previous year to the current year.
        /// </summary>
        /// <param name="year">The year to process carry forward for.</param>
        /// <param name="companyId">Optional company ID to filter processing. If null, processes all companies.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ProcessYearlyCarryForwardAsync(int year, Guid? companyId, CancellationToken cancellationToken);

        /// <summary>
        /// Triggers the monthly leave accrual credit calculation for a specific year and month.
        /// This can be called manually via the API endpoint.
        /// </summary>
        /// <param name="year">The year to process credits for.</param>
        /// <param name="month">The month to process credits for.</param>
        /// <param name="companyId">Optional company ID to filter processing. If null, processes all companies.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A task representing the asynchronous operation returning the number of employees processed.</returns>
        Task<int> TriggerMonthlyAccrualCreditsAsync(int year, short month, Guid? companyId, CancellationToken cancellationToken);

        /// <summary>
        /// Triggers the yearly carry forward calculation for a specific year.
        /// This can be called manually via the API endpoint.
        /// </summary>
        /// <param name="year">The year to process carry forward for.</param>
        /// <param name="companyId">Optional company ID to filter processing. If null, processes all companies.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A task representing the asynchronous operation returning the number of employees processed.</returns>
        Task<int> TriggerYearlyCarryForwardAsync(int year, Guid? companyId, CancellationToken cancellationToken);

        /// <summary>
        /// Processes yearly entitlement reset for all eligible employees based on leave policies.
        /// Resets leave entitlements on January 1st or configured Financial Year Start date.
        /// Recalculates entitlements with fresh allocation and processes carry-forwards as per policy.
        /// This operation is idempotent to prevent double resetting.
        /// </summary>
        /// <param name="year">The year to reset entitlements for.</param>
        /// <param name="companyId">Optional company ID to filter processing. If null, processes all companies.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ProcessYearlyEntitlementResetAsync(int year, Guid? companyId, CancellationToken cancellationToken);

        /// <summary>
        /// Triggers the yearly entitlement reset for a specific year.
        /// This can be called manually via the API endpoint.
        /// </summary>
        /// <param name="year">The year to reset entitlements for.</param>
        /// <param name="companyId">Optional company ID to filter processing. If null, processes all companies.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>A task representing the asynchronous operation returning the number of employees processed.</returns>
        Task<int> TriggerYearlyEntitlementResetAsync(int year, Guid? companyId, CancellationToken cancellationToken);

        /// <summary>
        /// Recalculates leave balances based on the current leave entitlements for the given year.
        /// </summary>
        /// <param name="year">The year for which leave balances should be recalculated.</param>
        /// <param name="companyId">Company ID to scope the recalculation.</param>
        /// <param name="empCode">Optional employee code filter.</param>
        /// <param name="empId">Optional employee id filter.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The number of employees whose balances were recalculated.</returns>
        Task<int> RecalculateLeaveBalancesAsync(int year, Guid companyId, string? empCode, int? empId, string? leaveTypeCode, CancellationToken cancellationToken);
    }
}
