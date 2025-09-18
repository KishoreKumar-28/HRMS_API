using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PersonalDataController : ControllerBase
    {
        private readonly IPersonalDataService _personalDataService;

        public PersonalDataController(IPersonalDataService personalDataService)
        {
            _personalDataService = personalDataService;
        }

        /// <summary>
        /// Get personal data list by optional filters (userId, personalId, isActive).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPersonalDataListAsync(
            CancellationToken ct,
            int? userId = null,
            int? personalId = null,
            bool? isActive = null)
        {
            var result = await _personalDataService.GetPersonalDataListAsync(userId, personalId, isActive, ct);
            if (result == null || !result.Any())
                return NotFound("No personal data found matching criteria.");
            return Ok(result);
        }

        /// <summary>
        /// Create a new personal data record.
        /// </summary>
        [HttpPost("create")]
        public async Task<IActionResult> CreatePersonalData([FromBody] PersonalDatumInDto dto, CancellationToken ct)
        {
            var result = await _personalDataService.CreatePersonalDataAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "Personal data created successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Personal data creation failed.");
        }

        /// <summary>
        /// Update an existing personal data record.
        /// </summary>
        [HttpPut("update")]
        public async Task<IActionResult> UpdatePersonalData([FromBody] PersonalDatumInDto dto, CancellationToken ct)
        {
            var result = await _personalDataService.UpdatePersonalDataAsync(dto, ct);
            return result
                ? Ok("Personal data updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Personal data update failed.");
        }

        /// <summary>
        /// Soft delete a personal data record by ID.
        /// </summary>
        [HttpDelete("delete/{personalId}")]
        public async Task<IActionResult> DeletePersonalData(
            int personalId,
            [FromQuery] int deletedBy,
            [FromQuery] string reason,
            CancellationToken ct)
        {
            var result = await _personalDataService.DeletePersonalDataAsync(personalId, deletedBy, reason, ct);
            return result
                ? Ok("Personal data deleted successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete personal data.");
        }
    }
}
