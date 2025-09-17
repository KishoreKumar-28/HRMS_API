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
    public class PassportDataController : ControllerBase
    {
        private readonly IPassportDataService _passportDataService;

        public PassportDataController(IPassportDataService passportDataService)
        {
            _passportDataService = passportDataService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPassportDataListAsync(
            CancellationToken ct,
            int? userId = null,
            int? passportId = null,
            bool? isActive = null)
        {
            var result = await _passportDataService.GetPassportDataListAsync(userId, passportId, isActive, ct);
            if (result == null || !result.Any())
                return NotFound("No passport data found matching criteria.");
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePassportData([FromBody] PassportDatumInDto dto, CancellationToken ct)
        {
            var result = await _passportDataService.CreatePassportDataAsync(dto, ct);
            return result
                ? StatusCode(StatusCodes.Status201Created, "Passport data created successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Passport data creation failed.");
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdatePassportData([FromBody] PassportDatumInDto dto, CancellationToken ct)
        {
            var result = await _passportDataService.UpdatePassportDataAsync(dto, ct);
            return result
                ? Ok("Passport data updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Passport data update failed.");
        }

        [HttpDelete("delete/{passportId}")]
        public async Task<IActionResult> DeletePassportData(int passportId, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            var result = await _passportDataService.DeletePassportDataAsync(passportId, deletedBy, reason, ct);
            return result
                ? Ok("Passport data deleted successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Failed to delete passport data.");
        }
    }
}
