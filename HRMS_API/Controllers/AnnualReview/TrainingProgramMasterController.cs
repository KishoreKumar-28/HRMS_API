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
    /// Controller for managing training program masters.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TrainingProgramMasterController : ControllerBase
    {
        private readonly ITrainingProgramMasterService _service;
        private readonly CurrentUserAccessor _userAccessor;

        public TrainingProgramMasterController(ITrainingProgramMasterService service, CurrentUserAccessor userAccessor)
        {
            _service = service;
            _userAccessor = userAccessor;
        }

        /// <summary>
        /// Retrieves training programs for a company.
        /// </summary>
        /// <param name="companyId">Optional. The company ID.</param>
        /// <param name="id">Optional. The specific program ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>A list of programs or a single program.</returns>
        [HttpGet("programs")]
        [ProducesResponseType(typeof(List<TrainingProgramMasterDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPrograms([FromQuery] Guid? companyId, [FromQuery] int? id, CancellationToken ct)
        {
            var targetCompanyId = companyId ?? _userAccessor.CompanyId();
            if (targetCompanyId == Guid.Empty) return BadRequest("Invalid CompanyId");

            var result = await _service.GetProgramsAsync(targetCompanyId, id, ct);
            return Ok(result);
        }

        /// <summary>
        /// Creates a new training program.
        /// </summary>
        /// <param name="dto">The create details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The ID of the created program.</returns>
        [HttpPost("programs")]
        [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateProgram([FromBody] TrainingProgramMasterCreateDto dto, CancellationToken ct)
        {
            int userId = _userAccessor.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information.");

            if (dto.CompanyId == Guid.Empty) dto.CompanyId = _userAccessor.CompanyId();

            var id = await _service.CreateProgramAsync(dto, userId, ct);
            return CreatedAtAction(nameof(GetPrograms), new { id }, id);
        }

        /// <summary>
        /// Updates an existing training program.
        /// </summary>
        /// <param name="dto">The update details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Success message.</returns>
        [HttpPut("programs")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProgram([FromBody] TrainingProgramMasterUpdateDto dto, CancellationToken ct)
        {
            try
            {
                int userId = _userAccessor.UserIdInt();
                if (userId <= 0) return Unauthorized("Invalid user information.");

                if (dto.CompanyId == Guid.Empty) dto.CompanyId = _userAccessor.CompanyId();

                await _service.UpdateProgramAsync(dto, userId, ct);
                return Ok(new { message = "Program updated successfully" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Deactivates a training program.
        /// </summary>
        /// <param name="id">The program ID.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Success message.</returns>
        [HttpDelete("programs/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteProgram(int id, CancellationToken ct)
        {
            int userId = _userAccessor.UserIdInt();
            if (userId <= 0) return Unauthorized("Invalid user information.");

            var companyId = _userAccessor.CompanyId();
            await _service.DeleteProgramAsync(id, companyId, userId, ct);
            return Ok(new { message = "Program deactivated successfully" });
        }
    }
}
