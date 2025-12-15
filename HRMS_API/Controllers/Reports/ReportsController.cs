using HRMS_Application.Interfaces.Reports;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Reports
{
    /// <summary>
    /// Provides reporting endpoints for various HRMS data including biometric attendance logs.
    /// All endpoints support filtering, date range queries, and return structured responses with metadata.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReportsController"/> class.
        /// </summary>
        /// <param name="reportService">Service for generating reports.</param>
        public ReportsController(IReportService reportService)
        {
            _reportService = reportService ?? throw new ArgumentNullException(nameof(reportService));
        }

        /// <summary>
        /// Retrieves biometric punch logs for specified employees within a date range.
        /// </summary>
        /// <param name="request">Biometric report request containing employee codes and date range.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Biometric report with metadata.</returns>
        /// <response code="200">Success.</response>
        /// <response code="400">Validation error.</response>
        [HttpPost("biometric")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBiometricReport(
            [FromBody] BiometricReportRequest request,
            CancellationToken ct = default)
        {
            AppLogger.Info($"GetBiometricReport API called with {request?.EmployeeCodes?.Count ?? 0} employee codes");

            var result = await _reportService.GetBiometricReportAsync(
                request?.EmployeeCodes,
                request?.StartDate,
                request?.EndDate,
                ct);

            if (!result.Success)
            {
                AppLogger.Info($"GetBiometricReport failed: {result.Message}");
                return BadRequest(result);
            }

            AppLogger.Info($"GetBiometricReport completed successfully with {result.TotalRecords} records");
            return Ok(result);
        }
    }
}
