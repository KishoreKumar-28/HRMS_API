using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.StatutoryReport;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.StatutoryReport;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security;


namespace HRMS_API.Controllers.StatutoryReport
{
    [Authorize]
    [Route("api/statutory-report")]
    [ApiController]
    public class StatutoryReportController : ControllerBase
    {
        private readonly IStatutoryReportService _svc;
        private readonly CurrentUserAccessor _me;
        public StatutoryReportController(IStatutoryReportService svc, CurrentUserAccessor me)
        {
            _svc=svc;
            _me=me;
        }

        [HttpPost("list")]
        public async Task<ActionResult<StatutoryReportDto>> StatutoryReportList(
                  [FromBody] StatutoryRequestDto req,
                  CancellationToken ct)
        {
            var uid = _me.UserIdInt();
            var result = await _svc.GetStatutoryReportAsync(req, ct);
            return Ok(result);
        }

    }
}
