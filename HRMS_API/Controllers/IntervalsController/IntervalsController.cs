using HRMS_Application.Interfaces.IIntervals;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IntervalsController : ControllerBase
    {
        private readonly IIntervalsService _intervalsService;

        public IntervalsController(IIntervalsService intervalsService)
        {
            _intervalsService = intervalsService;
        }

        [HttpGet("dashboard-summary")]
        public async Task<IActionResult> GetDashboardSummary([FromQuery] Guid companyId, [FromQuery] short branchId)
        {
            var result = await _intervalsService.GetDashboardSummaryAsync(companyId, branchId);
            return Ok(result);
        }
    }
}
