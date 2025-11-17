using HRMS_Application.Interfaces.IIntervals;
using HRMS_Domain.Models.DTOs.Intervals;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers
{
    /// <summary>
    /// Provides endpoints for retrieving Intervals dashboard metrics,
    /// project insights, resource summary, and month-wise billable analysis.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class IntervalsController : ControllerBase
    {
        private readonly IIntervalsService _intervalsService;

        /// <summary>
        /// Initializes a new instance of the <see cref="IntervalsController"/> class.
        /// </summary>
        /// <param name="intervalsService">Service that handles Intervals API data processing.</param>
        public IntervalsController(IIntervalsService intervalsService)
        {
            _intervalsService = intervalsService;
        }

        /// <summary>
        /// Retrieves the Intervals dashboard summary including active projects,
        /// billable vs non-billable distribution, active clients, resource allocation,
        /// and month-wise utilization insights.
        /// </summary>
        /// <param name="companyId">The company identifier for which the Intervals token is configured.</param>
        /// <param name="branchId">The branch identifier associated with the stored Intervals token.</param>
        /// <returns>
        /// Returns a <see cref="IntervalsDashboardDto"/> object containing:
        /// <list type="bullet">
        /// <item>Active / Billable / Non-Billable Projects</item>
        /// <item>Active Client Counts</item>
        /// <item>Resource Allocation &amp; Billable Distribution</item>
        /// <item>Month-wise Billable &amp; Non-Billable Summary</item>
        /// </list>
        /// </returns>
        /// <response code="200">Returns the dashboard summary successfully.</response>
        /// <response code="400">If the input parameters are invalid.</response>
        /// <response code="500">If an unexpected error occurs while fetching Intervals data.</response>
        [HttpGet("dashboard-summary")]
        public async Task<IActionResult> GetDashboardSummary(
            [FromQuery] Guid companyId,
            [FromQuery] short branchId)
        {
            var result = await _intervalsService.GetDashboardSummaryAsync(companyId, branchId);
            return Ok(result);
        }
    }
}
