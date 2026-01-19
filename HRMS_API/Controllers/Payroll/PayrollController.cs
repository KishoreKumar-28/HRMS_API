using HRMS_Application.Interfaces.Payroll;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
           var result=await _svc.GetSalarySlipAsync(userId,month,year);
            return Ok(result);
        }
    }
}
