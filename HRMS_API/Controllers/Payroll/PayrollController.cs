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

        [HttpPost("payroll-run")]
        public async Task<IActionResult> PayrollRun(
            int month,
            int year,
            short? departmentId = null,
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
                ct
            );

            return Ok(new { Message = "Payroll run completed successfully." });
        }

        [HttpPost("payslip")]
        public async Task<IActionResult> GetSalarySlip(int userId, int month, int year)
        {
            var uid = _me.UserIdInt();
            if (uid != userId && !await _me.HasPermissionAsync(uid, PermissionConstants.Payroll.PayslipView))
                throw new ForbiddenException("You do not have permission to view others' payslips.");
            var result = await _svc.GetSalarySlipAsync(userId, month, year);
            return Ok(result);
        }

        [HttpGet("payroll-months")]
        public async Task<IActionResult> GetPayrollMonths(CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            var result = await _svc.GetPayrollMonthsAsync(uid, ct);
            return Ok(result);

        }
        [HttpGet("payroll-finalized-months")]
        public async Task<IActionResult> GetPayrollFinalizedMonths(CancellationToken ct = default)
        {
            var uid = _me.UserIdInt();
            var result = await _svc.GetPayrollFinalizedMonthsAsync(uid, ct);
            return Ok(result);
        }
    }
}
