using HRMS_Application.Interfaces.Dashboard;
using HRMS_Domain.Models.DTOs.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Dashboard
{
    /// <summary>
    /// Controller for dashboard-related endpoints.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardController"/> class.
        /// </summary>
        /// <param name="service">The dashboard service.</param>
        public DashboardController(IDashboardService service)
        {
            _service = service;
        }

        /// <summary>
        /// Gets dashboard data for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The dashboard data for the company.</returns>
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DashboardResponseDto))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet]
        public async Task<IActionResult> Get(Guid companyId, CancellationToken ct)
            => Ok(await _service.GetDashboardAsync(companyId, User, ct));
    }
}
