using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguageDataController : ControllerBase
    {
        private readonly ILanguageDataService _languageDataService;
        private readonly CurrentUserAccessor _user;

        public LanguageDataController(ILanguageDataService languageDataService, CurrentUserAccessor user)
        {
            _languageDataService = languageDataService;
            _user = user;
        }

        [HttpGet("GetAllLanguageData")]
        public async Task<IActionResult> GetLanguageDataList(CancellationToken ct, int? userId = null, int? languageDataId = null, bool? isActive = null)
        {
            if (userId.HasValue && userId <= 0)
                return BadRequest("userId must be greater than zero.");
            if (languageDataId.HasValue && languageDataId <= 0)
                return BadRequest("languageDataId must be greater than zero.");

            var result = await _languageDataService.GetLanguageDataListAsync(userId, languageDataId, isActive, ct);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateLanguageDataAsync([FromBody] LanguageDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid language data input.");
            if (!dto.CreatedBy.HasValue || dto.CreatedBy <= 0)
                return BadRequest("CreatedBy is required.");

            try
            {
                var result = await _languageDataService.CreateLanguageDataAsync(dto, ct);
                return result ? Ok("Language data created successfully.") : StatusCode(500, "Language data creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateLanguageDataAsync([FromBody] LanguageDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid language data input.");
            if (!dto.EditedBy.HasValue || dto.EditedBy <= 0)
                return BadRequest("EditedBy is required.");

            try
            {
                var result = await _languageDataService.UpdateLanguageDataAsync(dto, ct);
                return result ? Ok("Language data updated successfully.") : StatusCode(500, "Language data update failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{languageDataId}")]
        public async Task<IActionResult> DeleteLanguageData(int languageDataId, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (languageDataId <= 0 || deletedBy <= 0)
                return BadRequest("Invalid languageDataId or deletedBy.");

            try
            {
                var result = await _languageDataService.DeleteLanguageDataAsync(languageDataId, deletedBy, reason, ct);
                return result ? Ok("Language data deleted successfully.") : StatusCode(500, "Failed to delete language data.");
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
