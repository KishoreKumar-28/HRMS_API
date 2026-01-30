using HRMS_Application.Interfaces.Permissions;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserOnboarding;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using iTextSharp.text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.Threading;

namespace HRMS_API.Controllers.UserOnboarding.PreofferDocuments
{
    /// <summary>
    /// API controller responsible for managing and retrieving 
    /// pre-offer employee details during the onboarding process.
    /// </summary>
    [Authorize]
    [Route("api/preoffer-employee-detail")]
    [ApiController]
    public class PreofferEmployeeDetailController : ControllerBase
    {
        private readonly IPreofferEmployeeDetailService _preofferEmployeeDetailService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        private readonly IUserManagementService _userManagementService;

        /// <summary>
        /// Initializes a new instance of the <see cref="PreofferEmployeeDetailController"/> class.
        /// </summary>
        /// <param name="preofferEmployeeDetailService">
        /// Service for retrieving and managing pre-offer employee detail data.
        /// </param>
        /// <param name="user">Accessor for retrieving the currently logged-in user.</param>
        /// <param name="permissionValidator">Service to validate user permissions.</param>
        /// <param name="userManagementService">Service for user-related operations.</param>
        /// <param name="options">Permission settings configured in the application.</param>

        public PreofferEmployeeDetailController(
            IPreofferEmployeeDetailService preofferEmployeeDetailService,
            CurrentUserAccessor user,
            IUserPermissionValidator permissionValidator,
            IUserManagementService userManagementService,
            IOptions<PermissionSettings> options)
        {
            _preofferEmployeeDetailService = preofferEmployeeDetailService;
            _user = user;
            _permissionValidator = permissionValidator;
            _userManagementService = userManagementService;
            _options = options.Value;
        }
        /// <summary>
        /// Calculates a salary breakup from the provided compensation components.
        /// </summary>
        /// <param name="annualCTC">The annual cost to company.</param>
        /// <param name="pfMonthly">Monthly provident fund amount.</param>
        /// <param name="performancePay">Performance pay amount.</param>
        /// <param name="retentionPay">Retention pay amount.</param>
        /// <param name="medicalInsurance">Medical insurance amount.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the calculated salary breakup (typically a <c>SalaryBreakupResult</c>).
        /// Returns <see cref="UnauthorizedObjectResult"/> when token doesn't contain valid user information,
        /// <see cref="BadRequestObjectResult"/> when company information in token is invalid,
        /// or throws <see cref="ForbiddenException"/> when the caller lacks permission.
        /// </returns>
        [HttpGet("calculate-salary-breakup")]
        public async Task<IActionResult> CalculateSalaryBreakup(decimal annualCTC,
    decimal performancePay,
    decimal retentionPay,
    decimal medicalInsurance, decimal pfMonthly = 1800, CancellationToken ct = default)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (loggedCompanyId == Guid.Empty)
                return BadRequest("Invalid company information in token.");
            if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {

                var result = _preofferEmployeeDetailService.CalculateSalaryBreakup(annualCTC, pfMonthly, performancePay, retentionPay, medicalInsurance);
                return Ok(result);
            }
            throw new ForbiddenException("You do not have permission to calculate salary breakup");
        }
        /// <summary>
        /// Calculates an ESI-aware salary breakup from the provided compensation components.
        /// </summary>
        /// <param name="annualCTC">The annual cost to company.</param>
        /// <param name="pfMonthly">Monthly provident fund amount.</param>
        /// <param name="performancePay">Performance pay amount.</param>
        /// <param name="retentionPay">Retention pay amount.</param>
        /// <param name="medicalInsurance">Medical insurance amount.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the calculated ESI salary breakup (a <c>ESISalaryBreakupResult</c>).
        /// Returns <see cref="UnauthorizedObjectResult"/> when token doesn't contain valid user information,
        /// <see cref="BadRequestObjectResult"/> when company information in token is invalid,
        /// or throws <see cref="ForbiddenException"/> when the caller lacks permission.
        /// </returns>
        [HttpGet("calculate-esi-salary-breakup")]
        public async Task<IActionResult> CalculateESISalaryBreakup(decimal annualCTC,
   decimal performancePay,
   decimal retentionPay,
   decimal medicalInsurance, decimal pfMonthly = 1800, CancellationToken ct = default)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");

            if (loggedCompanyId == Guid.Empty)
                return BadRequest("Invalid company information in token.");
            if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {

                var result = _preofferEmployeeDetailService.CalculateESISalaryBreakup(annualCTC, pfMonthly, performancePay, retentionPay, medicalInsurance);
                return Ok(result);
            }
            throw new ForbiddenException("You do not have permission to calculate salary breakup");
        }
        /// <summary>
        /// Creates a new pre-offer employee detail record during the onboarding process.
        /// </summary>
        /// <param name="dto">
        /// The data transfer object containing pre-offer employee details such as personal,
        /// employment, and document-related information required before formal onboarding.
        /// </param>
        /// <param name="ct">Cancellation token to handle request cancellation.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> containing the created pre-offer employee details
        /// when the operation is successful.
        /// </returns>
        /// <response code="200">Pre-offer employee detail created successfully.</response>
        /// <response code="400">Invalid company information found in the authentication token.</response>
        /// <response code="401">Invalid or missing user information in the authentication token.</response>
        /// <response code="403">User does not have permission to manage onboarding documents.</response>

        [HttpPost("create-preoffer-employee-detail")]
        public async Task<IActionResult> CreatePreofferEmployeeDetailAsync([FromBody] PreofferEmployeeDetailCreateDto dto, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();
            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (loggedCompanyId == Guid.Empty)
                return BadRequest("Invalid company information in token.");
            if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                var result = await _preofferEmployeeDetailService.CreatePreofferEmployeeDetailAsync(dto, ct);
                return Ok(result);
            }
            throw new ForbiddenException("You do not have permission to create preoffer employee detail");
        }
        /// <summary>
        /// Retrieves the pre-offer employee detail for the specified temporary user ID.
        /// </summary>
        /// <param name="tempUserId">The temporary user ID for which to retrieve details.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> containing the pre-offer employee detail.
        /// Returns <see cref="UnauthorizedObjectResult"/> when token doesn't contain valid user information,
        /// <see cref="BadRequestObjectResult"/> when company information in token is invalid,
        /// or throws <see cref="ForbiddenException"/> when the caller lacks permission.
        /// </returns>
        [HttpGet("get-preoffer-employee-detail/{tempUserId}")]
        public async Task<IActionResult> GetPreofferEmployeeDetailAsync([FromRoute] int tempUserId, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();
            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (loggedCompanyId == Guid.Empty)
                return BadRequest("Invalid company information in token.");
            if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsView, ct))
            {
                var result = await _preofferEmployeeDetailService.GetPreofferEmployeeDetailByTempUserIdAsync(tempUserId, ct);
                return Ok(result);

            }
            throw new ForbiddenException("You do not have permission to view preoffer employee detail");
        }
        /// <summary>
        /// Updates an existing pre-offer employee detail record.
        /// </summary>
        /// <param name="dto">The DTO containing the pre-offer employee detail update information.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the update operation:
        /// - <see cref="OkObjectResult"/> with a boolean value indicating success when update succeeds.
        /// - <see cref="UnauthorizedObjectResult"/> when token doesn't contain valid user information.
        /// - <see cref="BadRequestObjectResult"/> when company information in token is invalid.
        /// - Throws <see cref="ForbiddenException"/> when the caller lacks the required permission.
        /// </returns>
        [HttpPut("update-preoffer-employee-detail")]
        public async Task<IActionResult> UpdatePreofferEmployeeDetailAsync([FromBody] PreofferEmployeeDetailUpdateDto dto, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();
            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (loggedCompanyId == Guid.Empty)
                return BadRequest("Invalid company information in token.");
            if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                var result = await _preofferEmployeeDetailService.UpdatePreofferEmployeeDetailAsync(dto, ct);
                return Ok(result);
            }
            throw new ForbiddenException("You do not have permission to update preoffer employee detail");
        }
        /// <summary>
        /// Marks the pre-offer as accepted for the specified temporary user ID.
        /// </summary>
        /// <param name="tempUserId">The temporary user ID for which to accept the offer.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the acceptance operation.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("preoffer-acceptance")]
        public async Task<IActionResult> ProfferAcceptance(int tempUserId, CancellationToken ct)
        {
                var result = await _preofferEmployeeDetailService.UpdateAcceptOffer(tempUserId, ct);                
                return Ok(result); 
        }
        /// <summary>
        /// Marks the pre-offer as rejected for the specified temporary user ID.
        /// </summary>
        /// <param name="tempUserId">The temporary user ID for which to reject the offer.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the rejection operation.
        /// </returns>
        [AllowAnonymous]
        [HttpPost("preoffer-reject")]
        public async Task<IActionResult> ProfferReject(int tempUserId, CancellationToken ct)
        {
            var result = await _preofferEmployeeDetailService.UpdateRejectOffer(tempUserId, ct);
            return Ok(result);
        }
        /// <summary>
        /// Sends the appointment letter email to the specified temporary user.
        /// </summary>
        /// <param name="tempUserId">The temporary user ID to whom the appointment letter email will be sent.</param>
        /// <param name="ct">Cancellation token to cancel the operation.</param>
        /// <returns>
        /// An <see cref="IActionResult"/> indicating the result of the email sending operation.
        /// Returns <see cref="UnauthorizedObjectResult"/> when token doesn't contain valid user information,
        /// <see cref="BadRequestObjectResult"/> when company information in token is invalid,
        /// or throws <see cref="ForbiddenException"/> when the caller lacks permission.
        /// </returns>
        [HttpPost("send-appointment-letter-email/{tempUserId}")]
        public async Task<IActionResult> SendAppointmentLetterEmailAsync([FromRoute] int tempUserId, CancellationToken ct)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();
            if (loggedUserId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (loggedCompanyId == Guid.Empty)
                return BadRequest("Invalid company information in token.");
            if (await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsManage, ct))
            {
                var result = await _preofferEmployeeDetailService.SendAppointmentLetter(tempUserId, ct);
                return Ok(result);
            }
            throw new ForbiddenException("You do not have permission to send appointment letter email");
        }

        /// <summary>
        /// Returns candidates whose joining date is today or any future date,
        /// based on MRFs created by the logged-in user.
        /// </summary>
        /// <remarks>
        /// Only records where offer date ≥ today and both pre-offer and post-offer statuses
        /// are marked as Accepted will be included.
        /// </remarks>
        /// <param name="pageNo">Page number for pagination (default is 1).</param>
        /// <param name="pageSize">Number of records per page (default is 10).</param>
        /// <param name="searchText"></param>
        /// <param name="sortOrder">Sort order: "asc" or "desc" (default is "asc").</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>
        /// 200 OK – List of candidates with candidate name, gender, position, MRF number, DOJ, and offer release date.<br/>
        /// 401 – Invalid user token.<br/>
        /// 400 – Invalid company information.<br/>
        /// </returns>
        [HttpGet("joining-today-and-future")]
        public async Task<IActionResult> GetJoiningTodayAndFutureAsync(
            string? searchText = null,
            int? pageNo = 1,
            int? pageSize = 10,
            string? sortOrder = "asc",
            CancellationToken ct = default)
        {
            var loggedUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user.");

            if (companyId == Guid.Empty)
                return BadRequest("Invalid company information.");

            var result = await _preofferEmployeeDetailService.GetJoiningTodayAndFutureAsync(
                loggedUserId, searchText, pageNo, pageSize, sortOrder, ct);

            return Ok(result);
        }

        /// <summary>
        /// Retrieves a paginated list of Pre-Offer/Post-Offer letters with optional filtering.
        /// </summary>
        /// <remarks>
        /// This endpoint allows filtering by:
        /// - CandidateId: Filter by specific candidate
        /// - TempUserId: Filter by temporary user ID
        /// - EmployeeId: Filter by permanent employee/user ID
        /// - CompanyId: Filter by company
        /// - SearchText: Search in candidate name, position, or employee codes
        /// 
        /// Results include document URLs for both pre-offer and post-offer letters (if available).
        /// </remarks>
        /// <param name="candidateId">Optional filter by candidate ID</param>
        /// <param name="tempUserId">Optional filter by temporary user ID</param>
        /// <param name="employeeId">Optional filter by permanent employee ID</param>
        /// <param name="companyId">Optional filter by company ID</param>
        /// <param name="searchText">Optional search text</param>
        /// <param name="pageNo">Page number (default: 1)</param>
        /// <param name="pageSize">Items per page (default: 10, max: 100)</param>
        /// <param name="sortOrder">Sort order: "asc" or "desc" (default: "desc")</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>
        /// 200 OK – Paginated list of pre-offer/post-offer letter details<br/>
        /// 401 – Invalid user token<br/>
        /// 400 – Invalid company information<br/>
        /// 403 – Insufficient permissions
        /// </returns>
        [HttpGet("preoffer-letters")]
        [ProducesResponseType(typeof(PagedResult<PreofferLetterListDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetPreofferLettersAsync(
            [FromQuery] int? candidateId = null,
            [FromQuery] int? tempUserId = null,
            [FromQuery] int? employeeId = null,
            [FromQuery] Guid? companyId = null,
            [FromQuery] string? searchText = null,
            [FromQuery] int? pageNo = 1,
            [FromQuery] int? pageSize = 10,
            [FromQuery] string? sortOrder = "desc",
            CancellationToken ct = default)
        {
            var loggedUserId = _user.UserIdInt();
            var loggedCompanyId = _user.CompanyId();

            if (loggedUserId <= 0)
                return Unauthorized("Invalid user.");

            if (loggedCompanyId == Guid.Empty)
                return BadRequest("Invalid company information.");

            // Check permissions
            if (!await _user.HasPermissionAsync(loggedUserId, PermissionConstants.Onboarding.DocumentsView, ct))
            {
                throw new ForbiddenException("You do not have permission to view preoffer/postoffer letters.");
            }

            // If companyId filter is not provided, default to logged user's company
            Guid? filterCompanyId = companyId ?? loggedCompanyId;

            var result = await _preofferEmployeeDetailService.GetPreofferLettersAsync(
                candidateId,
                tempUserId,
                employeeId,
                filterCompanyId,
                searchText,
                pageNo,
                pageSize,
                sortOrder,
                ct);

            return Ok(result);
        }
    }
}
