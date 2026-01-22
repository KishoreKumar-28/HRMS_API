using HRMS_Application.Interfaces.Payroll;
using HRMS_Application.Interfaces.StatutoryReport;
using HRMS_Domain.Models.DTOs.Payslip;
using HRMS_Domain.Models.DTOs.StatutoryReport;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace HRMS_API.Controllers.Payroll
{

    /// <summary>
    /// Controller for managing salary breakup operations in the Payroll module.
    /// </summary>

    [Authorize]
    [Route("api/salary-breakup")]
    [ApiController]
    public class SalaryBreakupController : ControllerBase
    {
        private readonly ISalaryBreakUpService _svc;
        private readonly CurrentUserAccessor _me;
        /// <summary>
        /// Initializes a new instance of the <see cref="SalaryBreakupController"/> class.
        /// </summary>
        /// <param name="svc">The salary breakup service.</param>
        /// <param name="me">The current user accessor.</param>

        public SalaryBreakupController(ISalaryBreakUpService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }
        /// <summary>
        /// Adds a new salary breakup.
        /// </summary>
        /// <param name="req">The salary breakup creation request.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Result of the add operation.</returns>

        [HttpPost("create")]
        public async Task<IActionResult> AddAsync(
                  [FromBody] CreateSalaryBreakUpDto req,
                  CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var result = await _svc.AddSalaryBreakUpAsync(req, uid, ct);
            return Ok(result);
        }
        /// <summary>
        /// Retrieves a paginated list of salary breakups based on the specified filter criteria.
        /// </summary>
        /// <param name="req">The request containing filter and pagination parameters.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A paged result containing salary breakup details.</returns>

        [HttpPost("list")]
        public async Task<ActionResult<PagedResult<SalaryBreakupDto>>> SalaryBreakUpList(
                  [FromBody] SalaryBreakUpRequest req,
                  CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var companyId = _me.CompanyId();
            int branchId = _me.BranchId();
            if(req==null)
                return BadRequest("Request body is missing.");
            if (companyId == null)
                return BadRequest("Company ID is missing in the token.");
            if (branchId<=0)
                return BadRequest("Branch ID is missing in the token.");
            if(req.Page <= 0 || req.PageSize <= 0)
                return BadRequest("Page and PageSize must be greater than zero.");
            if(req.DepartmentId.HasValue && req.DepartmentId <= 0)
                return BadRequest("DepartmentId must be a positive integer if provided.");
            if(req.UserId != null && req.UserId.Any(id => id <= 0))
                return BadRequest("All UserIds must be positive integers.");
            var result = await _svc.GetSalaryBreakupListAsync(companyId,branchId,req.DepartmentId,req.UserId,req.Page,req.PageSize, ct);
            return Ok(result);
        }
    }
}
