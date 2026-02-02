using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.StatutoryReport;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.StatutoryReport;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SendGrid.Helpers.Errors.Model;
using System.Security;


namespace HRMS_API.Controllers.StatutoryReport
{
    /// <summary>
    /// Controller for handling statutory report related API endpoints.
    /// </summary>
    [Authorize]
    [Route("api/statutory-report")]
    [ApiController]
    public class StatutoryReportController : ControllerBase
    {
        private readonly IStatutoryReportService _svc;
        private readonly CurrentUserAccessor _me;
        /// <summary>
        /// Initializes a new instance of the <see cref="StatutoryReportController"/> class.
        /// </summary>
        /// <param name="svc">The statutory report service.</param>
        /// <param name="me">The current user accessor.</param>

        public StatutoryReportController(IStatutoryReportService svc, CurrentUserAccessor me)
        {
            _svc = svc;
            _me = me;
        }
        /// <summary>
        /// Gets the statutory report list based on the specified request.
        /// </summary>
        /// <param name="req">The statutory report request DTO.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The statutory report DTO.</returns>

        [HttpPost("list")]
        public async Task<ActionResult<StatutoryReportDto>> StatutoryReportList(
                  [FromBody] StatutoryRequestDto req,
                  CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            //if (!await _me.HasPermissionAsync(uid, PermissionConstants.AttendanceReport.StatutoryView))
            //    throw new ForbiddenException("You do not have permission to view statutory report.");
            var result = await _svc.GetStatutoryReportAsync(req, ct);
            return Ok(result);
        }

    }
}
