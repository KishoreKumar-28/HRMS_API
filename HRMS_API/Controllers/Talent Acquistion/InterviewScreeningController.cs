using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Application.Services.TalentAcquisition;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.TalentAcquisition
{
    [Route("api/interviews")]
    [ApiController]
    public class InterviewController : ControllerBase
    {
        private readonly IInterviewService _service;
        private readonly CurrentUserAccessor _user;

        public InterviewController(IInterviewService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpGet("candidate-with-interviews")]
        public async Task<IActionResult> GetCandidatesWithInterviews(
     CancellationToken ct,
     int? candidateScreeningId = null,
     bool? isActive = null,
     int? statusId = null,  // This is interview status
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10)
        {
            Guid companyId = _user.CompanyId();
            short? branchId = (short?)_user.BranchId();

            var result = await _service.GetCandidatesWithInterviewsAsync(
                candidateScreeningId,
                isActive,
                statusId,
                searchText,
                pageNo,
                pageSize,
                companyId,
                branchId,
                ct);

            return Ok(result);
        }


        [HttpPost("create")]
        public async Task<IActionResult> CreateInterview([FromBody] InterviewCreateDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _service.CreateInterviewAsync(dto, loggedInUserId, ct);
            return result ? Ok("Interview created successfully.") : StatusCode(500, "Failed to create interview.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateInterview([FromBody] InterviewUpdateDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _service.UpdateInterviewAsync(dto, loggedInUserId, ct);
            return result ? Ok("Interview updated successfully.") : NotFound("Interview not found.");
        }


        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteInterview(
     int interviewId,
     [FromHeader(Name = "Reason")] string? reasonToDelete, // bind header
     CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _service.DeleteInterviewAsync(interviewId, loggedInUserId, reasonToDelete, ct);

            return result
                ? Ok("Interview deleted successfully.")
                : NotFound("Interview not found.");
        }

        [HttpGet("my-interviews")]
        public async Task<IActionResult> GetCandidateInterviews(
     int? candidateId = null,
     int? interviewId = null,
     bool? isActive = true,
     int? statusId = null,
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _service.GetCandidateInterviewsWithFeedbackAsync(
                loggedInUserId,
                candidateId,
                interviewId,
                isActive,
                statusId, 
                searchText,
                pageNo,
                pageSize,
                ct);

            return Ok(result);
        }



        [HttpPut("{interviewId}/feedback")]
        public async Task<IActionResult> UpdateFeedback(
      int interviewId,
      [FromBody] UpdateInterviewFeedbackDto dto,
      CancellationToken ct)
        {
            if (dto == null)
                return BadRequest(new { Message = "Invalid request payload." });

            // Simulate logged-in user; in real scenario, extract from JWT/Claims
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            // Ensure the route id and dto id match
            if (dto.InterviewId != interviewId)
                return BadRequest(new { Message = "InterviewId mismatch between route and body." });

            var result = await _service.UpdateInterviewFeedbackAsync(dto, loggedInUserId, ct);

            if (!result)
                return NotFound(new { Message = "Interview not found or could not be updated." });

            return Ok(new
            {
                Message = "Feedback and status updated successfully.",
              
            });
        }

    }
}
