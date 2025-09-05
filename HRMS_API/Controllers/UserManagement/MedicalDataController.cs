using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalDataController : ControllerBase
    {
        private readonly IMedicalDataService _medicalDataService;
        private readonly CurrentUserAccessor _user;

        public MedicalDataController(IMedicalDataService medicalDataService, CurrentUserAccessor user)
        {
            _medicalDataService = medicalDataService;
            _user = user;
        }

        [HttpGet("GetAllMedicalData")]
        public async Task<IActionResult> GetMedicalDataList(CancellationToken ct, int? userId = null, int? medicalId = null, bool? isActive = null)
        {
            if (userId.HasValue && userId <= 0)
                return BadRequest("userId must be greater than zero.");
            if (medicalId.HasValue && medicalId <= 0)
                return BadRequest("medicalId must be greater than zero.");

            var result = await _medicalDataService.GetMedicalDataListAsync(userId, medicalId, isActive, ct);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateMedicalDataAsync([FromBody] MedicalDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid medical data input.");
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                return BadRequest("CreatedBy is required.");

            try
            {
                var result = await _medicalDataService.CreateMedicalDataAsync(dto, ct);
                return result ? Ok("Medical data created successfully.") : StatusCode(500, "Medical data creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateMedicalDataAsync([FromBody] MedicalDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid medical data input.");
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                return BadRequest("EditedBy is required.");

            try
            {
                var result = await _medicalDataService.UpdateMedicalDataAsync(dto, ct);
                return result ? Ok("Medical data updated successfully.") : StatusCode(500, "Medical data update failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{medicalId}")]
        public async Task<IActionResult> DeleteMedicalData(int medicalId, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (medicalId <= 0 || deletedBy <= 0)
                return BadRequest("Invalid medicalId or deletedBy.");

            try
            {
                var result = await _medicalDataService.DeleteMedicalDataAsync(medicalId, deletedBy, reason, ct);
                return result ? Ok("Medical data deleted successfully.") : StatusCode(500, "Failed to delete medical data.");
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
