using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonalDataController : ControllerBase
    {
        private readonly IPersonalDataService _personalDataService;
        public PersonalDataController(IPersonalDataService personalDataService)
        {
            _personalDataService = personalDataService;
        }

        [HttpGet("GetAllPersonalData")]
        public async Task<IActionResult> GetPersonalDataList(CancellationToken ct,int? userId = null, int? personalId = null,bool ? IsActive = null)
        {
            if (userId <= 0)
            {
                return BadRequest("userId must be greater than zero.");
            }
            if (personalId <= 0)
            {
                return BadRequest("personalId must be greater than zero.");
            }

            var result = await _personalDataService.GetPersonalDataListAsync(userId, personalId, IsActive, ct);

            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePersonalDataAsync(PersonalDatumInDto dto,CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid personal data input.");
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                return BadRequest("CreatedBy is required for creating the personal data.");


            try
            {
                var result = await _personalDataService.CreatePersonalDataAsync(dto,ct);
                return result ? Ok("User personal data created successfully.") : StatusCode(500, "personal data creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdatePersonalDataAsync(PersonalDatumInDto dto,CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid personal data input.");
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                return BadRequest("EditedBy is required for updating the personal data.");


            try
            {
                var result = await _personalDataService.UpdatePersonalDataAsync(dto, ct);
                return result ? Ok("User personal data updated successfully.") : StatusCode(500, "personal data updation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{personalId}")]
        public async Task<IActionResult> DeletePersonalData(int personalId, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (personalId <= 0 || deletedBy <= 0) return BadRequest("Invalid personal ID or deletedBy.");

            try
            {
                var result = await _personalDataService.DeletePersonalDataAsync(personalId, deletedBy, reason, ct);
                return result ? Ok("Personal data deleted successfully.") : StatusCode(500, "Failed to delete personal data.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
