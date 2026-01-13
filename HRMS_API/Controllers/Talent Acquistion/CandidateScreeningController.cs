using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Net;
using System.Security;

namespace HRMS_API.Controllers.TalentAcquisition
{
    /// <summary>
    /// Controller for Candidate Screening operations: create, update, delete candidates and manage experiences,
    /// approvals and retrieving candidate lists (personal and company-wide).
    /// </summary>
    [Route("api/candidate-screening")]
    [ApiController]
    [Produces("application/json")]
    public class CandidateScreeningController : ControllerBase
    {
        private readonly ICandidateScreeningService _service;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        /// <summary>
        /// Constructor
        /// </summary>
        public CandidateScreeningController(ICandidateScreeningService service, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _service = service;
            _user = user;
            _options = options.Value;
        }

        /// <summary>
        /// Get candidates allocated to the current logged-in user.
        /// </summary>
        /// <remarks>
        /// Returns a paged result of candidates assigned to the calling user. Supports optional filtering by candidateId, mrfId,
        /// activity status and free-text search over candidate fields.
        /// </remarks>
        /// <param name="ct">Cancellation token</param>
        /// <param name="candidateId">Optional specific candidate id to fetch</param>
        /// <param name="mrfId">Optional MRF id filter</param>
        /// <param name="isActive">Optional active/inactive filter</param>
        /// <param name="searchText">Optional search text applied to multiple candidate fields</param>
        /// <param name="pageNo">Page number (default 1)</param>
        /// <param name="pageSize">Page size (default 10)</param>
        /// <returns>PagedResult of CandidateScreeningDto</returns>
        [HttpGet("get-my-allocated-candidate")]
        [ProducesResponseType(typeof(PagedResult<CandidateScreeningDto>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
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

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MyCandidate, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.GetCandidateListAsync(
                loggedInUserId, candidateId, mrfId, isActive, searchText, pageNo, pageSize, ct);

            return Ok(result);
        }

        /// <summary>
        /// Create a new candidate screening record.
        /// </summary>
        /// <param name="dto">Candidate screening input DTO</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>200 OK on success, 401 if token invalid, 403 if unauthorized</returns>
        [HttpPost("create")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        public async Task<IActionResult> CreateCandidate([FromBody] CandidateScreeningInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.CandidateCreate, ct))
                throw new SecurityException("You do not have permission.");

            var candidateId = await _service.CreateCandidateAsync(dto, loggedInUserId, ct);

            return Ok(new
            {
                Message = "Candidate created successfully.",
                CandidateId = candidateId
            });
        }


        /// <summary>
        /// Update an existing candidate screening record.
        /// </summary>
        /// <param name="dto">Candidate screening input DTO (must include CandidateId)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>200 OK on success, 401 if token invalid, 404 if not found</returns>
        [HttpPut("update")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        public async Task<IActionResult> UpdateCandidate([FromBody] CandidateScreeningInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.CandidateCreate, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.UpdateCandidateAsync(dto, loggedInUserId, ct);
            return result ? Ok("Candidate updated successfully.") : StatusCode(500, "Failed to update candidate.");
        }

        /// <summary>
        /// Soft-delete a candidate screening record.
        /// </summary>
        /// <param name="candidateId">Id of the candidate to delete</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>200 OK on success, 401 if token invalid, 404 if not found</returns>
        [HttpDelete("delete/{candidateId}")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> DeleteCandidate(int candidateId, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.CandidateDelete, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.DeleteCandidateAsync(candidateId, loggedInUserId, ct);
            return result ? Ok("Candidate deleted successfully.") : StatusCode(500, "Failed to delete candidate.");
        }

        /// <summary>
        /// Get all candidates in the company (HR view) with optional filters and pagination.
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        /// <param name="candidateId">Optional candidate id filter</param>
        /// <param name="mrfId">Optional MRF id filter</param>
        /// <param name="statusId">Optional candidate status id filter</param>
        /// <param name="searchText">Optional text search</param>
        /// <param name="pageNo">Page number (default 1)</param>
        /// <param name="pageSize">Page size (default 10)</param>
        /// <returns>Paged result of candidates</returns>
        [HttpGet("get-all-candidate-list")]
        [ProducesResponseType(typeof(PagedResult<CandidateScreeningDtos>), (int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        [ProducesResponseType((int)HttpStatusCode.Forbidden)]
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

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.MRFCandidate, ct))
                throw new SecurityException("You do not have permission.");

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

        /// <summary>
        /// Approve a candidate (used by reviewers/managers).
        /// </summary>
        /// <param name="request">Candidate approval request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>200 OK if approved, 404 if candidate not found</returns>
        [HttpPost("approve")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> ApproveCandidate([FromBody] CandidateApprovalRequest request, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user in token.");

            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.CandidateAction, ct))
                throw new SecurityException("You do not have permission.");

            var success = await _service.ApproveCandidateAsync(loggedInUserId, request, ct);

            if (!success)
                return NotFound(new { Message = "Candidate not found" });

            return Ok(new { Message = "Candidate approved successfully" });
        }

        /// <summary>
        /// Update candidate overall status (select candidate for an offer or other overall status).
        /// </summary>
        /// <param name="request">Overall status update request</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>200 OK on success, 404 if candidate not found</returns>
        [HttpPost("select-candidate")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> UpdateCandidateOverallStatus([FromBody] UpdateCandidateOverallStatusRequest request, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.CandidateAction, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _service.UpdateCandidateOverallStatusAsync(loggedInUserId, request, ct);

            if (!result)
                return NotFound($"Candidate with ID {request.CandidateId} not found.");

            return Ok("Candidate Overall Status updated successfully.");
        }

        ///// <summary>
        ///// Generate Offer for candidate (e.g., release offer).
        ///// </summary>
        ///// <param name="req">Offer Generate request</param>
        ///// <param name="ct">Cancellation token</param>
        ///// <returns>200 OK with message on success, 400 BadRequest when inputs invalid</returns>
        //[HttpPost("generate-offer")]
        //public async Task<IActionResult> GenerateOffer([FromBody] GenerateOfferRequest req, CancellationToken ct)
        //{
        //    if (!int.TryParse(_user.UserId, out var loggedUserId))
        //        return Unauthorized("Invalid user in token.");

        //    var response = await _service.GenerateAndSaveOfferFromPreofferTemplateAsync(
        //        req, loggedUserId, ct);

        //    if (!response.Success)
        //        return BadRequest(new { message = response.Message });

        //    return Ok(new
        //    {
        //        message = response.Message,
        //        offerLetterUrl = response.OfferLetterUrl
        //    });
        //}

        ///// <summary>
        ///// Release whole candidate approval (e.g., release offer).
        ///// </summary>
        ///// <param name="request">Whole approval request</param>
        ///// <param name="ct">Cancellation token</param>
        ///// <returns>200 OK with message on success, 400 BadRequest when inputs invalid</returns>
        //[HttpPost("release-offer")]
        //[ProducesResponseType((int)HttpStatusCode.OK)]
        //[ProducesResponseType((int)HttpStatusCode.BadRequest)]
        //[ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        //public async Task<IActionResult> ApproveOverallCandidate([FromBody] CandidateWholeApprovalRequest request, CancellationToken ct)
        //{
        //    if (request == null || request.CandidateId <= 0)
        //        return BadRequest(new { message = "Invalid request" });

        //    if (!int.TryParse(_user.UserId, out int loggedInUserId))
        //        return Unauthorized(new { message = "Invalid user in token." });

        //    if (!await _user.HasPermissionAsync(loggedInUserId, _options.CandidateScreenings.CandidateHRManage, ct))
        //        throw new SecurityException("You do not have permission.");

        //    var response = await _service.ApproveWholeCandidateAsync(loggedInUserId, request, ct);

        //    if (!response.Success)
        //        return BadRequest(new { message = response.Message });

        //    return Ok(new { message = response.Message });
        //}

        /// <summary>
        /// Create multiple candidate experience entries (batch).
        /// </summary>
        /// <param name="dtos">Collection of CreateCandidateExperienceDto</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>200 OK on success, 400 BadRequest when payload empty</returns>
        [Authorize]
        [HttpPost("create-experience")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.Unauthorized)]
        public async Task<IActionResult> CreateBatch([FromBody] IEnumerable<CreateCandidateExperienceDto> dtos, CancellationToken ct)
        {
            if (dtos == null || !dtos.Any())
                return BadRequest("Payload is null or empty");

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.CandidateCreate, ct))
                throw new SecurityException("You do not have permission.");

            var created = await _service.CreateManyAsync(dtos, loggedInUserId, ct);

            return Ok("Candidate Experience created successfully.");
        }

        /// <summary>
        /// Update a candidate experience entry.
        /// </summary>
        /// <param name="candidateId">Candidate Id</param>
        /// <param name="dto">Update DTO</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>200 OK on success, 401 if not authorized, 404 if not found</returns>
        [Authorize]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] List<UpdateCandidateExperienceDto> dto,CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid user in token.");
            if (!await _user.HasPermissionAsync(loggedInUserId, PermissionConstants.TalentAcquisition.CandidateCreate, ct))
                throw new SecurityException("You do not have permission.");

            var ok = await _service.UpdateAsync(dto, loggedInUserId, ct);

            if (!ok)
                return NotFound("No candidate experience records found to update.");

            return Ok("Candidate experience updated successfully.");
        }




        /// <summary>
        /// Delete a candidate experience entry.
        /// </summary>
        /// <param name="id">Experience id</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>200 OK on success, 404 if not found</returns>
        [Authorize]
        [HttpDelete("{id:int}")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid user in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.TalentAcquisition.CandidateDelete, ct))
                throw new SecurityException("You do not have permission.");

            var ok = await _service.DeleteAsync(id, userId, ct);

            if (!ok) return NotFound($"Candidate Experience with Id={id} not found.");

            return Ok("Candidate Experience deleted successfully.");
        }
    }
}
