using HRMS_Application.Interfaces.AnnualReview;
using HRMS_Domain.Models.DTOs.AnnualReview;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;
using static HRMS_Domain.Models.DTOs.AnnualReview.TrainingNeedDto;

namespace HRMS_API.Controllers.AnnualReview
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class AnnualReviewController : ControllerBase
    {
        private readonly IAnnualReviewService _service;
        private readonly CurrentUserAccessor _user;

        public AnnualReviewController(IAnnualReviewService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost("initiate")]
        public async Task<IActionResult> InitiateReview([FromBody] AnnualReviewInitiateDto dto, CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            var result = await _service.InitiateReviewAsync(dto, userId, ct);
            return Ok(result);
        }

        [HttpPost("save-attributes")]
        public async Task<IActionResult> SaveAttributes([FromBody] AttributeResponseSaveDto dto, CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            await _service.SaveAttributeResponsesAsync(dto, userId, ct);
            return Ok(new { message = "Attribute responses saved successfully." });
        }

        [HttpPost("save-reflections")]
        public async Task<IActionResult> SaveReflections([FromBody] ReflectionAnswerSaveDto dto, CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            await _service.SaveReflectionAnswersAsync(dto, userId, ct);
            return Ok(new { message = "Reflection answers saved successfully." });
        }

        [HttpPost("save-training-needs")]
        public async Task<IActionResult> SaveTrainingNeeds([FromBody] TrainingNeedSaveDto dto, CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            await _service.SaveTrainingNeedsAsync(dto, userId, ct);
            return Ok(new { message = "Training needs saved successfully." });
        }

        [HttpGet("details/{id}")]
        public async Task<IActionResult> GetDetails(int id, CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            var result = await _service.GetReviewDetailsAsync(id, userId, ct);
            return Ok(result);
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitReview([FromBody] AnnualReviewSubmitDto dto, CancellationToken ct)
        {
            int userId = _user.UserIdInt();
            await _service.SubmitReviewAsync(dto, userId, ct);
            return Ok(new { message = "Annual Review submitted to manager successfully." });
        }

        // Manager Workflow APIs
        [HttpGet("manager/list/{quarterlyReviewId}")]
        public async Task<IActionResult> GetManagerEmployees(
            int quarterlyReviewId,
            [FromQuery] int? userId,
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            int managerId = _user.UserIdInt();

            var result = await _service.GetManagerEmployeesForReviewAsync(
                managerId,
                quarterlyReviewId,
                userId,
                search,
                pageNumber,
                pageSize,
                ct);

            return Ok(result);
        }


        [HttpGet("manager/detail/{annualReviewId}")]
        public async Task<IActionResult> GetEmployeeReviewDetail(int annualReviewId, [FromQuery] int userId, CancellationToken ct)
        {
            int managerId = _user.UserIdInt();
            var result = await _service.GetEmployeeReviewDetailForManagerAsync(annualReviewId, managerId, userId, ct);
            return Ok(result);
        }

        [HttpPost("manager/save-attributes")]
        public async Task<IActionResult> SaveManagerAttributeReview([FromBody] ManagerAttributeSaveDto dto, CancellationToken ct)
        {
            int managerId = _user.UserIdInt();
            await _service.SaveManagerAttributeReviewAsync(dto, managerId, ct);
            return Ok(new { message = "Manager attribute ratings and comments saved successfully." });
        }

        [HttpPost("manager/submit-final")]
        public async Task<IActionResult> SubmitManagerReviewFinal([FromBody] ManagerFinalSubmitDto dto, CancellationToken ct)
        {
            int managerId = _user.UserIdInt();
            await _service.SubmitManagerReviewFinalAsync(dto, managerId, ct);
            // Result is void, so just return success message
            return Ok(new { message = "Annual Review signed-off and submitted to HR Manager successfully." });
        }

        [HttpGet("hr/annual-review-detail")]
        [ProducesResponseType(typeof(AnnualReviewDetailsDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetHrEmployeeAnnualReviewDetailAsync(
    [FromQuery] int annualReviewId,
    [FromQuery] int userId,
    CancellationToken ct)
        {
            if (annualReviewId <= 0 || userId <= 0)
                return BadRequest("Invalid annualReviewId or userId.");

            var hrUserId = _user.UserIdInt();
            var companyId = _user.CompanyId();

            if (hrUserId <= 0 || companyId == Guid.Empty)
                return Unauthorized("Invalid HR context.");

            var result =
                await _service.GetEmployeeAnnualReviewDetailForHrAsync(
                    annualReviewId,
                    userId,
                    hrUserId,
                    companyId,
                    ct);

            return Ok(result);
        }

    }
}
