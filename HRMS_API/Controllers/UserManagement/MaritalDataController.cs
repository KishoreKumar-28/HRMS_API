using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Services.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.UserManagement
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaritalDataController : ControllerBase
    {
        private readonly IMaritalDataService _maritalDataService;
        private readonly CurrentUserAccessor _user;
        public MaritalDataController(IMaritalDataService maritalDataService, CurrentUserAccessor user)
        {
            _maritalDataService = maritalDataService;
            _user = user;
        }

        [HttpGet("GetAllMaritalData")]
        public async Task<IActionResult> GetMaritalDataList(CancellationToken ct, int? martialInfoId = null, bool? IsActive = null)
        {           
            if (martialInfoId <= 0)
            {
                return BadRequest("martialInfoId must be greater than zero.");
            }

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            var result = await _maritalDataService.GetMaritalDataListAsync(userId, martialInfoId, IsActive, ct);

            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid marital data input.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
          
            try
            {
                var result = await _maritalDataService.CreateMaritalDataAsync(dto, userId, ct);
                return result ? Ok("User marital data created successfully.") : StatusCode(500, "marital data creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdateMaritalDataAsync(MaritalDatumInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid marital data input.");
            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }
            try
            {
                var result = await _maritalDataService.UpdateMaritalDataAsync(dto, userId, ct);
                return result ? Ok("User marital data updated successfully.") : StatusCode(500, "marital data update failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("delete/{maritalInfoId}")]
        public async Task<IActionResult> DeleteMaritalData(int maritalInfoId, CancellationToken ct)
        {
            if (maritalInfoId <= 0 ) return BadRequest("Invalid marital ID.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
            {
                return Unauthorized("Invalid user information in token.");
            }

            try
            {
                var result = await _maritalDataService.DeleteMaritalDataAsync(maritalInfoId, userId, ct);
                return result ? Ok("Marital data deleted successfully.") : StatusCode(500, "Failed to delete marital data.");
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
