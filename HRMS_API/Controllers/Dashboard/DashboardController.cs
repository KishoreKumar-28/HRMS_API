using HRMS_Application.Interfaces.Dashboard;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Dashboard;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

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
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _permissions;

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardController"/> class.
        /// </summary>
        /// <param name="service">The dashboard service.</param>
        /// <param name="user">The current user accessor.</param>
        /// <param name="permissions">The permission settings.</param>
        public DashboardController(IDashboardService service, CurrentUserAccessor user, IOptions<PermissionSettings> permissions)
        {
            _service = service ?? throw new ArgumentNullException(nameof(_service));
            _user = user ?? throw new ArgumentNullException(nameof(_user));
            _permissions = permissions?.Value ?? throw new ArgumentNullException(nameof(_permissions));
        }

        /// <summary>
        /// Gets dashboard data for the specified company.
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The dashboard data for the company.</returns>
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(DashboardResponseDto))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken ct)
        {

            var result = await _service.GetDashboardAsync(_user, ct);
            return Ok(result);
        }
       
    }
}
