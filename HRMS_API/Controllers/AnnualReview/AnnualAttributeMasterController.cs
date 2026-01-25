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
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AnnualAttributeMasterController : ControllerBase
    {
        private readonly IAnnualAttributeMasterService _service;
        private readonly CurrentUserAccessor _userAccessor;

        public AnnualAttributeMasterController(IAnnualAttributeMasterService service, CurrentUserAccessor userAccessor)
        {
            _service = service;
            _userAccessor = userAccessor;
        }

        #region Attribute Master (Categories)

        /// <summary>
        /// Retrieves the attribute categories for a company.
        /// </summary>
        /// <param name="companyId">Optional. The company ID.</param>
        /// <param name="id">Optional. The specific attribute ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A list of attribute categories or a single category.</returns>
        [HttpGet("attributes")]
        [ProducesResponseType(typeof(List<AnnualAttributeMasterDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAttributes([FromQuery] Guid? companyId, [FromQuery] int? id, CancellationToken ct)
        {
            var targetCompanyId = companyId ?? _userAccessor.CompanyId();
            if (targetCompanyId == Guid.Empty) return BadRequest("Invalid CompanyId");

            var result = await _service.GetAttributesAsync(targetCompanyId, id, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new attribute category.
        /// </summary>
        /// <param name="dto">The create details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The ID of the created category.</returns>
        [HttpPost("attributes")]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateAttribute([FromBody] AnnualAttributeMasterCreateDto dto, CancellationToken ct)
        {
            int userId = _userAccessor.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information.");

            var id = await _service.CreateAttributeAsync(dto, userId, ct);
            return CreatedAtAction(nameof(GetAttributes), new { id }, id);
        }

        /// <summary>
        /// Updates an existing attribute category.
        /// </summary>
        /// <param name="dto">The update details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Success message.</returns>
        [HttpPut("attributes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateAttribute([FromBody] AnnualAttributeMasterUpdateDto dto, CancellationToken ct)
        {
            try
            {
                int userId = _userAccessor.UserIdInt();
                if (userId <= 0) return Unauthorized("Invalid user information.");

                if (dto.CompanyId == Guid.Empty) dto.CompanyId = _userAccessor.CompanyId();

                await _service.UpdateAttributeAsync(dto, userId, ct);
                return Ok(new { message = "Attribute updated successfully" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Deactivates an attribute category.
        /// </summary>
        /// <param name="id">The category ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Success message.</returns>
        [HttpDelete("attributes/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteAttribute(int id, CancellationToken ct)
        {
            int userId = _userAccessor.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information.");

            var companyId = _userAccessor.CompanyId();
            await _service.DeleteAttributeAsync(id, companyId, userId, ct);
            return Ok(new { message = "Attribute deactivated successfully" });
        }

        #endregion

        #region Attribute Questions

        /// <summary>
        /// Retrieves the behavioral questions.
        /// </summary>
        /// <param name="attributeId">Optional. Filter by category.</param>
        /// <param name="questionId">Optional. The specific question ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A list of questions.</returns>
        [HttpGet("questions")]
        [ProducesResponseType(typeof(List<AnnualAttributeQuestionDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetQuestions([FromQuery] int? attributeId, [FromQuery] int? questionId, CancellationToken ct)
        {
            var result = await _service.GetQuestionsAsync(attributeId, questionId, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new behavioral question under a category.
        /// </summary>
        /// <param name="dto">The create details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The ID of the created question.</returns>
        [HttpPost("questions")]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateQuestion([FromBody] AnnualAttributeQuestionCreateDto dto, CancellationToken ct)
        {
            int userId = _userAccessor.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information.");

            var id = await _service.CreateQuestionAsync(dto, userId, ct);
            return CreatedAtAction(nameof(GetQuestions), new { questionId = id }, id);
        }

        /// <summary>
        /// Updates an existing behavioral question.
        /// </summary>
        /// <param name="dto">The update details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Success message.</returns>
        [HttpPut("questions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateQuestion([FromBody] AnnualAttributeQuestionUpdateDto dto, CancellationToken ct)
        {
            try
            {
                int userId = _userAccessor.UserIdInt();
                if (userId <= 0) return Unauthorized("Invalid user information.");

                await _service.UpdateQuestionAsync(dto, userId, ct);
                return Ok(new { message = "Question updated successfully" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Deactivates a behavioral question.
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

            await _service.DeleteQuestionAsync(id, userId, ct);
            return Ok(new { message = "Question deactivated successfully" });
        }

        #endregion
    }
}
