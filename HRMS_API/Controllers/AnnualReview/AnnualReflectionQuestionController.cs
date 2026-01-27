using HRMS_Application.Interfaces.AnnualReview.Masters;
using HRMS_Domain.Models.DTOs.AnnualReview.Masters;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers.AnnualReview
{
    /// <summary>
    /// Controller for managing annual reflection questions.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AnnualReflectionQuestionController : ControllerBase
    {
        private readonly IAnnualReflectionQuestionService _service;
        private readonly CurrentUserAccessor _userAccessor;

        public AnnualReflectionQuestionController(IAnnualReflectionQuestionService service, CurrentUserAccessor userAccessor)
        {
            _service = service;
            _userAccessor = userAccessor;
        }

        /// <summary>
        /// Retrieves reflection questions for a company.
        /// </summary>
        /// <param name="companyId">Optional. The company ID.</param>
        /// <param name="id">Optional. The specific question ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A list of questions or a single question.</returns>
        [HttpGet("questions")]
        [ProducesResponseType(typeof(List<AnnualReflectionQuestionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetQuestions([FromQuery] Guid? companyId, [FromQuery] int? id, CancellationToken ct)
        {
            var targetCompanyId = companyId ?? _userAccessor.CompanyId();
            if (targetCompanyId == Guid.Empty) return BadRequest("Invalid CompanyId");

            var result = await _service.GetQuestionsAsync(targetCompanyId, id, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new reflection question.
        /// </summary>
        /// <param name="dto">The create details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The ID of the created question.</returns>
        [HttpPost("questions")]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateQuestion([FromBody] AnnualReflectionQuestionCreateDto dto, CancellationToken ct)
        {
            int userId = _userAccessor.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information.");

            if (dto.CompanyId == Guid.Empty) dto.CompanyId = _userAccessor.CompanyId();

            var id = await _service.CreateQuestionAsync(dto, userId, ct);
            return CreatedAtAction(nameof(GetQuestions), new { id }, id);
        }

        /// <summary>
        /// Updates an existing reflection question.
        /// </summary>
        /// <param name="dto">The update details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Success message.</returns>
        [HttpPut("questions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateQuestion([FromBody] AnnualReflectionQuestionUpdateDto dto, CancellationToken ct)
        {
            try
            {
                int userId = _userAccessor.UserIdInt();
                if (userId <= 0) return Unauthorized("Invalid user information.");

                if (dto.CompanyId == Guid.Empty) dto.CompanyId = _userAccessor.CompanyId();

                await _service.UpdateQuestionAsync(dto, userId, ct);
                return Ok(new { message = "Question updated successfully" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Deactivates a reflection question.
        /// </summary>
        /// <param name="id">The question ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Success message.</returns>
        [HttpDelete("questions/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteQuestion(int id, CancellationToken ct)
        {
            int userId = _userAccessor.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information.");

            var companyId = _userAccessor.CompanyId();
            await _service.DeleteQuestionAsync(id, companyId, userId, ct);
            return Ok(new { message = "Question deactivated successfully" });
        }
    }
}
