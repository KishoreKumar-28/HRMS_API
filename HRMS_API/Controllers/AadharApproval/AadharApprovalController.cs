using HRMS_Application.Interfaces.AadharApproval;
using HRMS_Application.Interfaces.Approvals;
using HRMS_Application.Interfaces.Permissions;
using HRMS_Domain.Configuration;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HRMS_API.Controllers.AadharApproval
{
    /// <summary>
    /// Controller for handling Aadhar approval related operations.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AadharApprovalController : ControllerBase
    {
        
        private readonly IAadharApprovalService _approvalService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        private readonly IUserPermissionValidator _permissionValidator;
        /// <summary>
        /// Initializes a new instance of the <see cref="AadharApprovalController"/> class.
        /// </summary>
        /// <param name="approvalService">The Aadhar approval service.</param>
        /// <param name="user">The current user accessor.</param>
        /// <param name="options">The permission settings options.</param>
        /// <param name="userPermissionValidator">The user permission validator.</param>
        public AadharApprovalController(
            IAadharApprovalService approvalService,
            CurrentUserAccessor user,
            IOptions<PermissionSettings> options,
            IUserPermissionValidator userPermissionValidator)
        {
            _approvalService = approvalService;
            _user = user;
            _options = options.Value;
            _permissionValidator = userPermissionValidator;
        }
        /// <summary>
        /// Authenticates the Aadhar approval process and returns an authentication response.
        /// </summary>
        /// <param name="ct">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the authentication response.</returns>

        [HttpGet("authenticate")]
        public async Task<IActionResult> AuthenticateAsync(CancellationToken ct)
        {
            var response = await _approvalService.AuthenticateAsync(ct);
            if (response.IsSuccess)
                return Ok(response);
            else
                return StatusCode(response.StatusCode, response);
        }
        /// <summary>
        /// Generates an OTP for the specified Aadhar number.
        /// </summary>
        /// <param name="aadharNumber">The Aadhar number for which to generate the OTP.</param>
        /// <param name="ct">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the OTP generation response.</returns>

        [HttpPost("generate-otp")]
        public async Task<IActionResult> GenerateOTP(string aadharNumber,CancellationToken ct)
        {
            var response = await _approvalService.GenerateOTP(aadharNumber,ct);
            if (response.IsSuccess)
                return Ok(response);
            else
                return StatusCode(response.StatusCode, response);
        }
        /// <summary>
        /// Verifies the OTP for the specified reference ID and OTP value.
        /// </summary>
        /// <param name="referenceId">The reference ID associated with the OTP request.</param>
        /// <param name="otp">The OTP value to verify.</param>
        /// <param name="ct">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>An <see cref="IActionResult"/> containing the OTP verification response.</returns>

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOTP(string referenceId,string otp, CancellationToken ct)
        {
            var response = await _approvalService.VerifyOTP(referenceId, otp, ct);
            if (response.IsSuccess)
                return Ok(response);
            else
                return StatusCode(response.StatusCode, response);
        }
    }
}
