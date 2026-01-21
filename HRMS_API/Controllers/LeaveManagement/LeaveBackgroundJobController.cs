using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.LeaveManagement
{
    /// <summary>
    /// Controller for managing Leave Background Jobs.
    /// Provides endpoints to trigger monthly accrual credits and yearly carry forward processes.
    /// </summary>
    /// <remarks>
    /// All endpoints require authentication and admin permissions.
    /// Returns standard HTTP status codes: 200 for success, 400 for bad requests, 403 for forbidden, and 500 for internal errors.
    ///
    /// Requires permission(s):
    /// <list type="bullet">
    /// <item><description><c>LeaveManagement.ManageLeaveEntitlement</c></description></item>
    /// </list>
    /// </remarks>
    [Authorize]
    [Route("api/leave/background-jobs")]
    [ApiController]
    [Produces("application/json")]
    public class LeaveBackgroundJobController : ControllerBase
    {
        private readonly ILeaveBackgroundJobService _leaveBackgroundJobService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="LeaveBackgroundJobController"/> class.
        /// </summary>
        /// <param name="leaveBackgroundJobService">The service for managing leave background job operations.</param>
        /// <param name="user">The accessor for current user information.</param>
        /// <param name="permissions">The configured permission settings.</param>
        public LeaveBackgroundJobController(
            ILeaveBackgroundJobService leaveBackgroundJobService,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> permissions)
        {
            _leaveBackgroundJobService = leaveBackgroundJobService ?? throw new ArgumentNullException(nameof(leaveBackgroundJobService));
            _user = user ?? throw new ArgumentNullException(nameof(user));
        }

        /// <summary>
        /// Triggers the monthly leave accrual credit calculation for all eligible employees.
        /// </summary>
        /// <remarks>
        /// The system credits monthly leave entitlements to eligible employees based on leave policies
        /// configured for employee type, employee grade, and leave type by company.
        /// The credit amount is derived from the leave policy (e.g., 24 annual leave = 2 per month).
        /// 
        /// If companyId is not provided, uses the logged-in user's company.
        /// 
        /// Requires permission: <c>LeaveManagement.ManageLeaveEntitlement</c>
        /// </remarks>
        /// <param name="year">The year to process credits for.</param>
        /// <param name="month">The month to process credits for (1-12).</param>
        /// <param name="companyId">Optional company ID. If not provided, uses logged-in user's company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 with the number of employees processed, or HTTP 400/403 on error.</returns>
        /// <response code="200">Returns the number of employees processed successfully</response>
        /// <response code="400">If the year or month parameters are invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have required permissions</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("monthly-accrual-credits")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> TriggerMonthlyAccrualCredits(
            [FromQuery] int year,
            [FromQuery] short month,
            [FromQuery] Guid? companyId,
            CancellationToken ct)
        {
            // Validate user permissions
            var userId = _user.UserIdInt();
            var hasPermission = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.ManageLeaveEntitlement, ct);

            if (!hasPermission)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "You do not have permission to trigger monthly accrual credits." });
            }

            // Use logged-in user's company if not provided
            var targetCompanyId = companyId ?? _user.CompanyId();

            // Validate input parameters
            if (year < 2020 || year > 2100)
            {
                return BadRequest(new { message = "Invalid year. Year must be between 2020 and 2100." });
            }

            if (month < 1 || month > 12)
            {
                return BadRequest(new { message = "Invalid month. Month must be between 1 and 12." });
            }

            try
            {
                var employeesProcessed = await _leaveBackgroundJobService.TriggerMonthlyAccrualCreditsAsync(year, month, targetCompanyId, ct);

                return Ok(new
                {
                    message = "Monthly accrual credits processed successfully.",
                    companyId = targetCompanyId,
                    year,
                    month,
                    employeesProcessed,
                    processedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while processing monthly accrual credits.",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Triggers the yearly leave carry forward process for all eligible employees.
        /// </summary>
        /// <remarks>
        /// Handles the carry forward of unused leave balances from the previous year to the current year
        /// based on leave policies configured for each leave type.
        /// 
        /// If companyId is not provided, uses the logged-in user's company.
        /// 
        /// Requires permission: <c>LeaveManagement.ManageLeaveEntitlement</c>
        /// </remarks>
        /// <param name="year">The year to process carry forward for.</param>
        /// <param name="companyId">Optional company ID. If not provided, uses logged-in user's company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 with the number of employees processed, or HTTP 400/403 on error.</returns>
        /// <response code="200">Returns the number of employees processed successfully</response>
        /// <response code="400">If the year parameter is invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have required permissions</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("yearly-carry-forward")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> TriggerYearlyCarryForward(
            [FromQuery] int year,
            [FromQuery] Guid? companyId,
            CancellationToken ct)
        {
            // Validate user permissions
            var userId = _user.UserIdInt();
            var hasPermission = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.ManageLeaveEntitlement, ct);

            if (!hasPermission)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "You do not have permission to trigger yearly carry forward." });
            }

            // Use logged-in user's company if not provided
            var targetCompanyId = companyId ?? _user.CompanyId();

            // Validate input parameters
            if (year < 2020 || year > 2100)
            {
                return BadRequest(new { message = "Invalid year. Year must be between 2020 and 2100." });
            }

            try
            {
                var employeesProcessed = await _leaveBackgroundJobService.TriggerYearlyCarryForwardAsync(year, targetCompanyId, ct);

                return Ok(new
                {
                    message = "Yearly carry forward processed successfully.",
                    companyId = targetCompanyId,
                    year,
                    employeesProcessed,
                    processedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while processing yearly carry forward.",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Triggers the yearly entitlement reset process for all eligible employees.
        /// </summary>
        /// <remarks>
        /// Resets leave entitlements on January 1st or configured Financial Year Start date.
        /// Recalculates entitlements with fresh allocation based on leave policies.
        /// Processes carry-forwards from previous year as per policy configuration.
        /// This operation is idempotent - multiple calls for the same year will not cause double resetting.
        /// 
        /// If companyId is not provided, uses the logged-in user's company.
        /// 
        /// Requires permission: <c>LeaveManagement.ManageLeaveEntitlement</c>
        /// </remarks>
        /// <param name="year">The year to reset entitlements for.</param>
        /// <param name="companyId">Optional company ID. If not provided, uses logged-in user's company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 with the number of employees processed, or HTTP 400/403 on error.</returns>
        /// <response code="200">Returns the number of employees processed successfully</response>
        /// <response code="400">If the year parameter is invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have required permissions</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("yearly-entitlement-reset")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> TriggerYearlyEntitlementReset(
            [FromQuery] int year,
            [FromQuery] Guid? companyId,
            CancellationToken ct)
        {
            // Validate user permissions
            var userId = _user.UserIdInt();
            var hasPermission = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.ManageLeaveEntitlement, ct);

            if (!hasPermission)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "You do not have permission to trigger yearly entitlement reset." });
            }

            // Use logged-in user's company if not provided
            var targetCompanyId = companyId ?? _user.CompanyId();

            // Validate input parameters
            if (year < 2000 || year > 2100)
            {
                return BadRequest(new { message = "Invalid year. Year must be between 2000 and 2100." });
            }

            try
            {
                var employeesProcessed = await _leaveBackgroundJobService.TriggerYearlyEntitlementResetAsync(year, targetCompanyId, ct);

                return Ok(new
                {
                    message = "Yearly entitlement reset processed successfully.",
                    companyId = targetCompanyId,
                    year,
                    employeesProcessed,
                    processedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while processing yearly entitlement reset.",
                    error = ex.Message
                });
            }
        }

        /// <summary>
        /// Gets the status and configuration information for leave background jobs.
        /// </summary>
        /// <remarks>
        /// Returns information about the scheduled leave background jobs including
        /// monthly accrual credits, yearly carry forward, and yearly entitlement reset processes.
        /// 
        /// Requires permission: <c>LeaveManagement.ManageLeaveEntitlement</c>
        /// </remarks>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 with background job status information.</returns>
        /// <response code="200">Returns the background job status and configuration</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have required permissions</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet("status")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetBackgroundJobStatus(CancellationToken ct)
        {
            // Validate user permissions
            var userId = _user.UserIdInt();
            var hasPermission = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.ManageLeaveEntitlement, ct);

            if (!hasPermission)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "You do not have permission to view background job status." });
            }

            var now = DateTime.UtcNow;
            var nextMonthlyRun = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(1);
            var nextYearlyReset = new DateTime(now.Year + 1, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var nextYearlyCarryForward = new DateTime(now.Year, 12, 31, 0, 0, 0, DateTimeKind.Utc);

            if (now.Month == 12 && now.Day == 31)
            {
                nextYearlyCarryForward = nextYearlyCarryForward.AddYears(1);
            }

            return Ok(new
            {
                currentTime = now,
                monthlyAccrualCredits = new
                {
                    description = "Credits monthly leave entitlements based on leave policies",
                    schedule = "Runs on the 1st of every month at midnight UTC",
                    nextScheduledRun = nextMonthlyRun,
                    lastProcessedMonth = now.Month == 1 ? 12 : now.Month - 1,
                    lastProcessedYear = now.Month == 1 ? now.Year - 1 : now.Year
                },
                yearlyEntitlementReset = new
                {
                    description = "Resets leave entitlements with fresh allocation and processes carry-forwards",
                    schedule = "Runs on January 1st at midnight UTC (Financial Year Start)",
                    nextScheduledRun = nextYearlyReset,
                    lastProcessedYear = now.Month == 1 ? now.Year : now.Year - 1,
                    isIdempotent = true,
                    note = "Operation is idempotent - safe to run multiple times for the same year"
                },
                yearlyCarryForward = new
                {
                    description = "Processes carry forward of unused leave balances to the new year",
                    schedule = "Runs on December 31st at midnight UTC",
                    nextScheduledRun = nextYearlyCarryForward,
                    lastProcessedYear = now.Month == 1 ? now.Year - 1 : now.Year
                }
            });
        }

        /// <summary>
        /// Recalculates leave balances from current leave entitlements for the given year.
        /// </summary>
        /// <remarks>
        /// This endpoint re-evaluates <c>Balance</c> for each leave entitlement record for the given year.
        ///<br/>
        /// Requires permission: <c>LeaveManagement.ManageLeaveEntitlement</c>
        /// </remarks>
        /// <param name="request">Request payload containing year/company and optional filters.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>HTTP 200 with the number of employees processed.</returns>
        /// <response code="200">Returns the number of employees processed successfully</response>
        /// <response code="400">If the year/companyId parameters are invalid</response>
        /// <response code="401">If user is not authenticated</response>
        /// <response code="403">If user does not have required permissions</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpPost("leave-balance-recalculation")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> TriggerLeaveBalanceRecalculation(
            [FromBody] LeaveBalanceRecalculationRequestDto request,
            CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            var hasPermission = await _user.HasPermissionAsync(userId, PermissionConstants.LeaveManagement.ManageLeaveEntitlement, ct);

            if (!hasPermission)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "You do not have permission to trigger leave balance recalculation." });
            }

            try
            {
                var employeesProcessed = await _leaveBackgroundJobService.RecalculateLeaveBalancesAsync(
                    request.Year,
                    request.CompanyId,
                    request.EmpCode,
                    request.EmpId,
                    request.LeaveTypeCode,
                    ct);

                return Ok(new
                {
                    message = "Leave balances recalculated successfully.",
                    companyId = request.CompanyId,
                    year = request.Year,
                    empId = request.EmpId,
                    empCode = request.EmpCode,
                    leaveTypeCode = request.LeaveTypeCode,
                    employeesProcessed,
                    processedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An error occurred while recalculating leave balances.",
                    error = ex.Message
                });
            }
        }
    }
}
