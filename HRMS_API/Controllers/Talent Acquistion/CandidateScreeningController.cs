using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.TalentAcquisition
{
    [Route("api/candidate-screening")]
    [ApiController]
    public class CandidateScreeningController : ControllerBase
    {
        private readonly ICandidateScreeningService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        public CandidateScreeningController(ICandidateScreeningService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        [HttpGet("get-my-allocated-candidate")]
        public async Task<IActionResult> GetCandidateList(
        CancellationToken ct,
        int? candidateId = null,
        int? mrfId = null,
        bool? isActive = null,
        string? searchText = null,
        int pageNo = 1,
        int pageSize = 10)
                {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, _options.CandidateScreenings.CandidateView, ct))
                throw new SecurityException("You do not have permission.");
            var result = await _service.GetCandidateListAsync(
                loggedInUserId, candidateId, mrfId, isActive, searchText, pageNo, pageSize, ct);

            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateCandidate([FromBody] CandidateScreeningInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, _options.CandidateScreenings.CandidateManage, ct))
                throw new SecurityException("You do not have permission.");


            var result = await _service.CreateCandidateAsync(dto, loggedInUserId, ct);
            return result ? Ok("Candidate created successfully.") : StatusCode(500, "Failed to create candidate.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateCandidate([FromBody] CandidateScreeningInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, _options.CandidateScreenings.CandidateManage, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.UpdateCandidateAsync(dto, loggedInUserId, ct);
            return result ? Ok("Candidate updated successfully.") : StatusCode(500, "Failed to update candidate.");
        }

        [HttpDelete("delete/{candidateId}")]
        public async Task<IActionResult> DeleteCandidate(int candidateId, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, _options.CandidateScreenings.CandidateManage, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.DeleteCandidateAsync(candidateId, loggedInUserId, ct);
            return result ? Ok("Candidate deleted successfully.") : StatusCode(500, "Failed to delete candidate.");
        }

        [HttpGet("get-all-candidate-list")]
        public async Task<IActionResult> GetAllCandidateList(
     CancellationToken ct,
     int? candidateId = null,
     int? mrfId = null,
     int? statusId = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user in token.");

            var companyId = _user.CompanyId();
            if (companyId == Guid.Empty)
                return Unauthorized("Invalid or missing Company ID in token.");

            var branchId = _user.BranchId();
            if (branchId == null)
                return Unauthorized("Invalid or missing Branch ID in token.");

            // Permission check
            if (!await _user.HasPermissionAsync(loggedInUserId, _options.CandidateScreenings.CandidateHRView, ct))
                throw new SecurityException("You do not have permission.");

            // Call service with IsActive forced to true
            var result = await _service.GetCandidateListAsyncs(
                loggedInUserId,
                companyId,
                (short)branchId,
                candidateId,
                mrfId,
                statusId: statusId,
                searchText: searchText,
                pageNo: pageNo,
                pageSize: pageSize,
                ct: ct);

            return Ok(result);
        }



        [HttpPost("approve")]
        public async Task<IActionResult> ApproveCandidate([FromBody] CandidateApprovalRequest request, CancellationToken ct)
        {
            
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, _options.CandidateScreenings.CandidateHRManage, ct))
                throw new SecurityException("You do not have permission.");
            var success = await _service.ApproveCandidateAsync(loggedInUserId, request, ct);                                                                                                                        

            if (!success)
                return NotFound(new { Message = "Candidate not found" });

            return Ok(new { Message = "Candidate approved successfully" });
        }
        [HttpPost("select-candidate")]
        public async Task<IActionResult> UpdateCandidateOverallStatus([FromBody] UpdateCandidateOverallStatusRequest request, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _service.UpdateCandidateOverallStatusAsync(loggedInUserId, request, ct);

            if (!result)
                return NotFound($"Candidate with ID {request.CandidateId} not found.");

            return Ok("Candidate Overall Status updated successfully.");
        }

        [HttpPost("release-offer")]
        public async Task<IActionResult> ApproveOverallCandidate([FromBody] CandidateWholeApprovalRequest request, CancellationToken ct)
        {
            if (request == null || request.CandidateId <= 0)
                return BadRequest(new { message = "Invalid request" });

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized(new { message = "Invalid user in token." });
            if (!await _user.HasPermissionAsync(loggedInUserId, _options.CandidateScreenings.CandidateHRManage, ct))
                throw new SecurityException("You do not have permission.");
            var response = await _service.ApproveWholeCandidateAsync(loggedInUserId, request, ct);

            if (!response.Success)
                return BadRequest(new { message = response.Message });

            return Ok(new { message = response.Message });
        }

    }
}
