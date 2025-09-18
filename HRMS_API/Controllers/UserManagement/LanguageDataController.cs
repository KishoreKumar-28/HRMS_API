using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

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
        public async Task<IActionResult> GetLanguageDataList(
    CancellationToken ct,
    int? languageDataId = null,
    bool? isActive = null,
    int? userId = null,
    string? searchText = null,     
    int pageNo = 1,
    int pageSize = 10)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var result = await _languageDataService.GetLanguageDataListAsync(
                loggedInUserId,
                userId,
                languageDataId,
                isActive,
                searchText,   
                pageNo,
                pageSize,
                ct);

            AppLogger.Info($"[Controller] UserId={loggedInUserId} fetched language data. " +
                           $"Count={result.Items.Count()} TotalCount={result.TotalCount}");

            return Ok(result);
        }


        [HttpPost("create")]
        public async Task<IActionResult> CreateLanguageDataAsync([FromBody] LanguageDatumInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            dto.CreatedBy = loggedInUserId;

            try
            {
                var result = await _languageDataService.CreateLanguageDataAsync(dto, loggedInUserId, ct);
                return result ? Ok("Language data created successfully.") : StatusCode(500, "Language data creation failed.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error creating language data: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateLanguageDataAsync([FromBody] LanguageDatumInDto dto, CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            dto.EditedBy = loggedInUserId;

            try
            {
                var result = await _languageDataService.UpdateLanguageDataAsync(dto, loggedInUserId, ct);
                return result ? Ok("Language data updated successfully.") : StatusCode(500, "Language data update failed.");
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error updating language data: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{languageDataId}")]
        public async Task<IActionResult> DeleteLanguageData(
            int languageDataId,
            [FromQuery] string reason,
            CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("[Controller] Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            if (languageDataId <= 0)
            {
                AppLogger.Warn("[Controller] Invalid languageDataId received.");
                return BadRequest("Invalid languageDataId.");
            }

            try
            {
                var result = await _languageDataService.DeleteLanguageDataAsync(languageDataId, loggedInUserId, reason, ct);
                return result ? Ok("Language data deleted successfully.") : StatusCode(500, "Failed to delete language data.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[Controller] Error deleting language data: {ex.Message}");
                return StatusCode(500, ex.Message);
            }
        }
    }
}
