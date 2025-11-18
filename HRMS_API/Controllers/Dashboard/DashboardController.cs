using HRMS_Application.Interfaces.Dashboard;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.Dashboard;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Models.Request;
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
            var userId = _user.UserIdInt();

            var canViewDashboardHR = await _user.HasPermissionAsync(userId, _permissions.DashboardPermissions.ViewDashboardHR, ct);
            var canViewDashboardExecutive = await _user.HasPermissionAsync(userId, _permissions.DashboardPermissions.ViewDashboardExecutive, ct);

            if (!canViewDashboardHR && !canViewDashboardExecutive)
                return Forbid();

            var result = await _service.GetDashboardAsync(_user, ct);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves dashboard data filtered according to the specified criteria.
        /// </summary>
        /// <remarks>Returns a 200 OK response with the filtered dashboard data if the request is
        /// authorized. Returns 401 Unauthorized if the user is not authenticated, or 403 Forbidden if the user does not
        /// have permission to access the data.</remarks>
        /// <param name="filter">The filter criteria to apply to the dashboard data. Must not be null.</param>
        /// <param name="ct">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the filtered dashboard data if successful; otherwise, an
        /// appropriate error response.</returns>
        [HttpPost("compare")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(YearlyDashboardComparisonDto))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetFilteredDashboardData([FromBody] DashboardFilterRequestDto filter, CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            var canViewDashboardHR = await _user.HasPermissionAsync(userId, _permissions.DashboardPermissions.ViewDashboardHR, ct);
            var canViewDashboardExecutive = await _user.HasPermissionAsync(userId, _permissions.DashboardPermissions.ViewDashboardExecutive, ct);

            if (!canViewDashboardHR && !canViewDashboardExecutive)
                return Forbid();


            var result = await _service.GetFilteredDashboardDataAsync(_user, filter, ct);
            return Ok(result);
        }
    }
}
