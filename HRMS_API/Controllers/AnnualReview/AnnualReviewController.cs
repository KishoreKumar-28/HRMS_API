using HRMS_Application.Interfaces.AnnualReview;
using HRMS_Domain.Models.DTOs.AnnualReview;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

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
    }
}
