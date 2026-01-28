using HRMS_Application.Interfaces.Payroll;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_API.Controllers.Payroll
{
    /// <summary>
    /// API controller for payroll-related operations.
    /// </summary>
    [Authorize]
    [Route("api/payroll")]
    [ApiController]
    public class PayrollController : ControllerBase
    {
        private readonly IPayrollProcessService _svc;
        private readonly CurrentUserAccessor _me;
        /// <summary>
        /// Initializes a new instance of the <see cref="PayrollController"/> class.
        /// </summary>
        /// <param name="svc">The payroll process service.</param>
        /// <param name="me">The current user accessor.</param>
        public PayrollController(IPayrollProcessService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }

        /// <summary>
        /// Runs the payroll process for the specified month, year, and optional department.
        /// </summary>
        /// <param name="month">The month for which to run payroll (1-12).</param>
        /// <param name="year">The year for which to run payroll (>= 2000).</param>
        /// <param name="departmentId">Optional department ID to filter payroll run.</param>
        /// <param name="ct">Cancellation token for the operation.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the payroll run.</returns>
        [HttpPost("payroll-run")]
        public async Task<IActionResult> PayrollRun(
            int month,
            int year,
            short? departmentId = null,
            decimal? professionalTax = null,
            CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            var companyId = _me.CompanyId();
            short branchId = (short)_me.BranchId();
            if (month < 1 || month > 12)
                return BadRequest("Invalid month.");

            if (year < 2000)
                return BadRequest("Invalid year.");
            if (!await _me.HasPermissionAsync(uid, PermissionConstants.Payroll.PayrollRun, ct))
                throw new ForbiddenException("You do not have permission to run payroll.");

            await _svc.RunPayroll(
                companyId,
                branchId,
                month,
                year,
                uid,
                departmentId,   // pass nullable safely
                professionalTax,
                ct
            );

            return Ok(new { Message = "Payroll run completed successfully." });
        }

        /// <summary>
        /// Retrieves the salary slip for a specified user, month, and year.
        /// </summary>
        /// <param name="userId">The user ID for whom the salary slip is requested.</param>
        /// <param name="month">The month for which the salary slip is requested (1-12).</param>
        /// <param name="year">The year for which the salary slip is requested (>= 2000).</param>
        /// <returns>An <see cref="IActionResult"/> containing the salary slip data.</returns>
        [HttpPost("payslip")]
        public async Task<IActionResult> GetSalarySlip(int userId, int month, int year)
        {
            var uid = _me.UserIdInt();
            if (uid != userId && !await _me.HasPermissionAsync(uid, PermissionConstants.Payroll.PayslipView))
                throw new ForbiddenException("You do not have permission to view others' payslips.");
            var result = await _svc.GetSalarySlipAsync(userId, month, year);
            return Ok(result);
        }
        /// <summary>
        /// Retrieves the list of payroll months for the current user.
        /// <param name="year"></param>
        /// </summary>
        /// <param name="ct">Cancellation token for the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the payroll months data.</returns>

        [HttpGet("payroll-months")]
        public async Task<IActionResult> GetPayrollMonths(int year,CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            var result = await _svc.GetPayrollMonthsAsync(uid, year, ct);
            return Ok(result);

        }
        /// <summary>
        /// Retrieves the list of finalized payroll months for the current user.
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="year"></param>
        /// <param name="ct">Cancellation token for the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the finalized payroll months data.</returns>

        [HttpGet("payroll-finalized-months")]
        public async Task<IActionResult> GetPayrollFinalizedMonths(int userId,int year, CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            if (uid != userId && !await _me.HasPermissionAsync(uid, PermissionConstants.Payroll.PayslipView))
                throw new ForbiddenException("You do not have permission to view others' payslips.");
            var result = await _svc.GetPayrollFinalizedMonthsAsync(uid,year, ct);
            return Ok(result);
        }
    }
}
