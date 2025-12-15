using HRMS_Application.Interfaces.Reports;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Reports
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController: ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("biometric")]
        public IActionResult GetBiometricReport()
        {
            var report = _reportService.GetBiometricReport();
            return Ok(report);
        }
    }
}
