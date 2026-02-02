using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmployeeOffboarding
{
    /// <summary>
    /// API endpoints for retrieving and initiating employee offboarding clearances.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public sealed class OffboardingClearanceController : ControllerBase
    {
        private readonly IEmployeeOffboardingClearanceService _service;
        private readonly IClearanceTypeService _clearanceTypeService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the OffboardingClearanceController class with the specified offboarding
        /// clearance service and current user accessor.
        /// </summary>
        /// <param name="service">The service used to manage employee offboarding clearance operations. Cannot be null.</param>
        /// <param name="clearanceTypeService">The service used to retrieve clearance types. Cannot be null.</param>
        /// <param name="user">An accessor that provides information about the current user. Cannot be null.</param>
        public OffboardingClearanceController(
            IEmployeeOffboardingClearanceService service,
            IClearanceTypeService clearanceTypeService,
            CurrentUserAccessor user)
        {
            _service = service;
            _clearanceTypeService = clearanceTypeService;
            _user = user;
        }

        /// <summary>
        /// Gets a single offboarding clearance by its id.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingViewSelf</c>, <c>OffboardingManagement.OffboardingViewTeam</c>, or <c>OffboardingManagement.OffboardingViewCompany</c>
        /// </remarks>
        /// <param name="employeeClearanceId">The employee clearance id.</param>
        /// <response code="200">Returns the clearance record (or null if not found).</response>
        /// <response code="401">If the user is not authenticated.</response>
        /// <response code="403">If the user does not have permission.</response>
        [HttpGet("{employeeClearanceId:long}")]
        [ProducesResponseType(typeof(EmployeeOffboardingClearanceDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetById(long employeeClearanceId, CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.OffboardingViewCompany, ct);

            if (!canViewSelf && !canViewTeam && !canViewCompany)
                return Forbid();

            var result = await _service.GetByIdAsync(employeeClearanceId);
			if (result.EmployeeClearanceId == 0)
				return NotFound();
            return Ok(result);
        }

        /// <summary>
        /// Gets offboarding clearances for an employee and offboard id.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.OffboardingViewSelf</c>, <c>OffboardingManagement.OffboardingViewTeam</c>, or <c>OffboardingManagement.OffboardingViewCompany</c>
        /// </remarks>
        /// <param name="empId">Employee id.</param>
        /// <param name="offboardId">Offboarding id.</param>
        /// <response code="200">Returns the matching clearance records.</response>
        /// <response code="400">If <paramref name="empId"/> or <paramref name="offboardId"/> is invalid.</response>
        /// <response code="401">If the user is not authenticated.</response>
        /// <response code="403">If the user is not allowed to access the requested employee's data.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EmployeeOffboardingClearanceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetByEmpIdAndOffboardId(
            [FromQuery] int empId,
            [FromQuery] long offboardId,
            CancellationToken ct = default)
        {
            if (empId <= 0 || offboardId <= 0)
                return BadRequest("empId and offboardId are required");

            var loggedInUserId = _user.UserIdInt();

            var canViewSelf = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.OffboardingManagement.OffboardingViewSelf, ct);
            var canViewTeam = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.OffboardingManagement.OffboardingViewTeam, ct);
            var canViewCompany = await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.OffboardingManagement.OffboardingViewCompany, ct);

            if (!canViewSelf && !canViewTeam && !canViewCompany)
                return Forbid();

            // If user only has ViewSelf permission, restrict to their own data
            if (!canViewTeam && !canViewCompany && canViewSelf && empId != loggedInUserId)
                return Forbid();

            IEnumerable<EmployeeOffboardingClearanceDto> result = await _service.GetByEmpIdAndOffboardIdAsync(empId, offboardId);
            return Ok(result);
        }

        /// <summary>
        /// Manually triggers initiation (creation) of an offboarding clearance entry for an offboard record.
        /// </summary>
        /// <remarks>
        /// Requires permission: <c>OffboardingManagement.ManageOffboardingChecklists</c>
        /// 
        /// This endpoint is intended as a manual fallback if an automatic clearance-initiation trigger fails.
        /// Typically executed by HR.
        ///
        /// If the clearance already exists for the given OffboardId + ClearanceTypeId, the existing record is returned.
        /// </remarks>
        /// <param name="request">Initiation request containing offboard id and clearance type id.</param>
        /// <response code="200">Returns the created (or existing) clearance record.</response>
        /// <response code="400">If the request is invalid.</response>
        /// <response code="401">If the user is not authenticated.</response>
        /// <response code="403">If the user does not have permission.</response>
        [HttpPost("initiate")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeOffboardingClearanceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> InitiateOffboardingClearance(
            [FromBody] InitiateOffboardingClearanceRequestDto request,
            CancellationToken ct = default)
        {
            var userId = _user.UserIdInt();

            var canManageChecklists = await _user.HasPermissionAsync(userId, PermissionConstants.OffboardingManagement.ManageOffboardingChecklists, ct);
            if (!canManageChecklists)
                return Forbid();

            if (request is null || request.OffboardId <= 0)
                return BadRequest("offboardId is required");

			if (request.ClearanceTypeId.HasValue && request.ClearanceTypeId.Value <= 0)
				return BadRequest("clearanceTypeId must be > 0 when provided");

            var result = await _service.InitiateOffboardingClearanceAsync(request.OffboardId, request.ClearanceTypeId, userId);
            return Ok(result);
        }

        /// <summary>
        /// Gets all clearance types (optionally filtered by companyId).
        /// </summary>
        /// <param name="companyId">Optional company ID to filter clearance types (includes global types).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <response code="200">Returns clearance types.</response>
        /// <response code="401">If the user is not authenticated.</response>
        [HttpGet("types")]
        [ProducesResponseType(typeof(IEnumerable<ClearanceTypeDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetClearanceTypes([FromQuery] Guid? companyId = null, CancellationToken ct = default)
        {
            var result = await _clearanceTypeService.GetAllAsync(companyId);
            return Ok(result);
        }
    }
}
