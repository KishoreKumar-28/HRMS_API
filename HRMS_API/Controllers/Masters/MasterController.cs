using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static HRMS_Infrastructure.Repository.Masters.MasterRepo;

namespace HRMS_API.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly IMasterService _masterService;
        private readonly CurrentUserAccessor _user;

        public MasterController(IMasterService roleService, CurrentUserAccessor user)
        {
            _masterService = roleService;
            _user = user;
        }
        [Authorize]
        [HttpGet("Roles")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles([FromQuery] short? id, [FromQuery] string? name)
        {
            var roles = await _masterService.GetRolesAsync(id, name);
            return Ok(roles);
        }
        [Authorize]
        [HttpPost("Roles")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddRole([FromQuery] string roleName) 
        { 
            if (string.IsNullOrEmpty(roleName))
                return BadRequest("RoleName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId)) 
                return Unauthorized("Invalid or missing User ID in token."); 
            await _masterService.AddRoleAsync(roleName, userId); 
            return StatusCode(StatusCodes.Status201Created);
        }
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPut("Roles")] 
        public async Task<IActionResult> UpdateRole([FromQuery] short id, [FromQuery] string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName)) return BadRequest("RoleName should not be null or empty."); 
            if (!int.TryParse(_user.UserId, out int userId)) return Unauthorized("Invalid or missing User ID in token."); 
            var result = await _masterService.UpdateRoleAsync(id, roleName, userId); if (!result) return NotFound();
            return Ok(); 
        }
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("Roles")]
        public async Task<IActionResult> DeleteRole([FromQuery] short id) 
        { 
            if (id <= 0) return BadRequest("Id must be greater than 0."); 
            if (!int.TryParse(_user.UserId, out int userId)) return Unauthorized("Invalid or missing User ID in token.");
            var deleted = await _masterService.DeleteRoleAsync(id, userId);
            if (!deleted) return NotFound(); 
            return NoContent();
        }


        [HttpGet("countries")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Country>>> GetCountries([FromQuery] short? id, [FromQuery] string? name)
        {
            var countries = await _masterService.GetCountriesAsync(id, name);
            return Ok(countries);
        }

        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("countries")]
        public async Task<IActionResult> AddCountry([FromQuery] string countryName)
        {
            if (string.IsNullOrEmpty(countryName))
                return BadRequest("CountryName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddCountryAsync(countryName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPut("countries")]
        public async Task<IActionResult> UpdateCountry([FromQuery] short id, [FromQuery] string countryName)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                return BadRequest("CountryName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateCountryAsync(id, countryName, userId);
            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpDelete("countries")]
        public async Task<IActionResult> DeleteCountry([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteCountryAsync(id, userId);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("states")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<State>>> GetStates([FromQuery] short? id, [FromQuery] string? name)
        {
            var states = await _masterService.GetStatesAsync(id, name);
            return Ok(states);
        }

        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("states")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddState([FromQuery] string stateName)
        {
            if (string.IsNullOrEmpty(stateName))
                return BadRequest("StateName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddStateAsync(stateName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("states")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateState([FromQuery] short id, [FromQuery] string stateName)
        {
            if (string.IsNullOrWhiteSpace(stateName))
                return BadRequest("StateName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateStateAsync(id, stateName, userId);
            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [HttpDelete("states")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteState([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteStateAsync(id, userId);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
        [Authorize]
        [HttpGet("cities")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<City>>> GetCities([FromQuery] short? id, [FromQuery] string? name)
        {
            var cities = await _masterService.GetCitiesAsync(id, name);
            return Ok(cities);
        }

        [Authorize]
        [HttpPost("cities")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCity([FromQuery] string cityName)
        {
            if (string.IsNullOrEmpty(cityName))
                return BadRequest("CityName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddCityAsync(cityName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("cities")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCity([FromQuery] short id, [FromQuery] string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                return BadRequest("CityName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateCityAsync(id, cityName, userId);
            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [HttpDelete("cities")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCity([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteCityAsync(id, userId);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [Authorize]
        [HttpGet("departments")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartments([FromQuery] short? id, [FromQuery] string? name)
        {
            var departments = await _masterService.GetDepartmentsAsync(id, name);
            return Ok(departments);
        }

        [Authorize]
        [HttpPost("departments")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddDepartment([FromQuery] string departmentName)
        {
            if (string.IsNullOrEmpty(departmentName))
                return BadRequest("DepartmentName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddDepartmentAsync(departmentName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("departments")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDepartment([FromQuery] short id, [FromQuery] string departmentName)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
                return BadRequest("DepartmentName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateDepartmentAsync(id, departmentName, userId);
            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [HttpDelete("departments")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteDepartment([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteDepartmentAsync(id, userId);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [Authorize]
        [HttpGet("designations")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Designation>>> GetDesignations([FromQuery] short? id, [FromQuery] string? name)
        {
            var designations = await _masterService.GetDesignationsAsync(id, name);
            return Ok(designations);
        }

        [Authorize]
        [HttpPost("designations")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddDesignation([FromQuery] string designationName)
        {
            if (string.IsNullOrEmpty(designationName))
                return BadRequest("DesignationName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddDesignationAsync(designationName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("designations")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDesignation([FromQuery] short id, [FromQuery] string designationName)
        {
            if (string.IsNullOrWhiteSpace(designationName))
                return BadRequest("DesignationName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateDesignationAsync(id, designationName, userId);
            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [HttpDelete("designations")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteDesignation([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteDesignationAsync(id, userId);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [Authorize]
        [HttpGet("languages")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Language>>> GetLanguages([FromQuery] short? id, [FromQuery] string? name)
        {
            var languages = await _masterService.GetLanguagesAsync(id, name);
            return Ok(languages);
        }

        [Authorize]
        [HttpPost("languages")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddLanguage([FromQuery] string languageName)
        {
            if (string.IsNullOrEmpty(languageName))
                return BadRequest("LanguageName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddLanguageAsync(languageName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("languages")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateLanguage([FromQuery] short id, [FromQuery] string languageName)
        {
            if (string.IsNullOrWhiteSpace(languageName))
                return BadRequest("LanguageName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateLanguageAsync(id, languageName, userId);
            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [HttpDelete("languages")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteLanguage([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteLanguageAsync(id, userId);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [Authorize]
        [HttpGet("teams")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Team>>> GetTeams([FromQuery] short? id, [FromQuery] string? name)
        {
            var teams = await _masterService.GetTeamsAsync(id, name);
            return Ok(teams);
        }

        [Authorize]
        [HttpPost("teams")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddTeam([FromQuery] string teamName)
        {
            if (string.IsNullOrEmpty(teamName))
                return BadRequest("TeamName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddTeamAsync(teamName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("teams")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateTeam([FromQuery] short id, [FromQuery] string teamName)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                return BadRequest("TeamName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateTeamAsync(id, teamName, userId);
            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [HttpDelete("teams")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteTeam([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteTeamAsync(id, userId);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpGet("GetAllShifts")]
        public async Task<IActionResult> GetShiftList(
               CancellationToken ct,
               int? shiftId = null,
               bool? isActive = null)
        {
            if (shiftId.HasValue && shiftId <= 0)
                return BadRequest("shiftId must be greater than zero.");

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            IEnumerable<ShiftDto> result;

            if (_user.Roles.Contains("Basic User"))
            {

                result = await _masterService.GetShiftsAsync(
                    null,
                    true,
                    ct);
            }
            else
            {
                result = await _masterService.GetShiftsAsync(
                    shiftId,
                    isActive,
                    ct);
            }

            return Ok(result);
        }

        [HttpPost("createShifts")]
        public async Task<IActionResult> CreateShiftAsync([FromBody] ShiftInDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                var result = await _masterService.CreateShiftAsync(dto, userIdFromToken, ct);
                return result ? Ok("Shift record created successfully.") : StatusCode(500, "Creation failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("updateshifts")]
        public async Task<IActionResult> UpdateShiftAsync([FromBody] ShiftUpdateDto dto, CancellationToken ct)
        {
            if (dto == null) return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            try
            {
                var result = await _masterService.UpdateShiftAsync(dto, userIdFromToken, ct);
                return result ? Ok("Shift record updated successfully.") : StatusCode(500, "Update failed.");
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

        [HttpDelete("deleteshifts/{id}")]
        public async Task<IActionResult> DeleteShift(int id, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (id <= 0 || deletedBy <= 0)
                return BadRequest("Invalid id or deletedBy.");

            try
            {
                var result = await _masterService.DeleteShiftAsync(id, deletedBy, reason, ct);
                return result ? Ok("Shift record deleted successfully.") : StatusCode(500, "Delete failed.");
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

        [Authorize]
        [HttpGet("achievement-types")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<AchievementType>>> GetAchievementTypes([FromQuery] int? id, [FromQuery] string? typeName)
        {
            var achievementTypes = await _masterService.GetAchievementTypesAsync(id, typeName);
            return Ok(achievementTypes);
        }

        [Authorize]
        [HttpPost("achievement-types")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddAchievementType([FromQuery] string typeName)
        {
            if (string.IsNullOrEmpty(typeName))
                return BadRequest("TypeName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddAchievementTypeAsync(typeName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("achievement-types")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAchievementType([FromQuery] int id, [FromQuery] string typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return BadRequest("TypeName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateAchievementTypeAsync(id, typeName, userId);

            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [HttpDelete("achievement-types")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAchievementType([FromQuery] int id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteAchievementTypeAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
        [Authorize]
        [HttpGet("menus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<GetMenuDto>>> GetMenus([FromQuery] int? id)
        {
            var menus = await _masterService.GetMenusAsync(id);
            return Ok(menus);
        }
        [Authorize]
        [HttpPost("menus")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMenu([FromBody] MenuDto menuDto)
        {
            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
                return BadRequest("MenuName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddMenuAsync(menuDto, userId);

            return StatusCode(StatusCodes.Status201Created);
        }
        [Authorize]
        [HttpPut("menus/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateMenu(int id, [FromBody] MenuDto menuDto)
        {
            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
                return BadRequest("MenuName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateMenuAsync(id, menuDto, userId);

            if (!result)
                return NotFound($"Menu with ID {id} not found.");

            return Ok("Menu updated successfully.");
        }
        [Authorize]
        [HttpDelete("menus")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMenu([FromQuery] int id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteMenuAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
        [Authorize]
        [HttpGet("MenuTransactions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MenuTransactionDtos>>> GetMenuTransactions([FromQuery] long? id, [FromQuery] short? roleId)
        {
            var menuTransactions = await _masterService.GetMenuTransactionsAsync(id, roleId);
            return Ok(menuTransactions);
        }
        [Authorize]
        [HttpPost("MenuTransactions")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMenuTransaction([FromBody] MenuTransactionDto menuTransactionDto)
        {
            if (menuTransactionDto == null)
                return BadRequest("Invalid menu transaction data.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddMenuTransactionAsync(menuTransactionDto, userId);
            return StatusCode(StatusCodes.Status201Created);
        }
        [Authorize]
        [HttpPut("MenuTransactions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateMenuTransaction([FromQuery] long id, [FromBody] MenuTransactionDto menuTransactionDto)
        {
            if (menuTransactionDto == null)
                return BadRequest("Invalid menu transaction data.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateMenuTransactionAsync(id, menuTransactionDto, userId);

            if (!result)
                return NotFound();

            return Ok();
        }
        [Authorize]
        [HttpDelete("MenuTransactions")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMenuTransaction([FromQuery] long id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteMenuTransactionAsync(id, userId);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    
        [HttpGet("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MasterMetum>>> GetMasterMeta([FromQuery] short? id, [FromQuery] string? name)
        {
            var masters = await _masterService.GetMasterMetaAsync(id, name);
            return Ok(masters);
        }

        [HttpPost("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMasterMeta([FromQuery] string masterName)
        {
            if (string.IsNullOrEmpty(masterName))
                return BadRequest("MasterName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddMasterMetaAsync(masterName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateMasterMeta([FromQuery] short id, [FromQuery] string masterName)
        {
            if (string.IsNullOrWhiteSpace(masterName))
                return BadRequest("MasterName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateMasterMetaAsync(id, masterName, userId);
            if (!result) return NotFound();

            return Ok();
        }

        [HttpDelete("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMasterMeta([FromQuery] short id)
        {
            if (id <= 0) return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteMasterMetaAsync(id, userId);
            if (!deleted) return NotFound();

            return NoContent();
        }
        [HttpGet("ShiftType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ShiftType>>> GetShiftTypes([FromQuery] int? id, [FromQuery] string? name)
        {
            var shifts = await _masterService.GetShiftTypesAsync(id, name);
            return Ok(shifts);
        }

        // POST api/ShiftType
        [HttpPost("ShiftType")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddShiftType([FromQuery] string shiftTypeName)
        {
            if (string.IsNullOrWhiteSpace(shiftTypeName))
                return BadRequest("ShiftTypeName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddShiftTypeAsync(shiftTypeName, userId);
            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT api/ShiftType
        [HttpPut("ShiftType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateShiftType([FromQuery] int id, [FromQuery] string shiftTypeName)
        {
            if (string.IsNullOrWhiteSpace(shiftTypeName))
                return BadRequest("ShiftTypeName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateShiftTypeAsync(id, shiftTypeName, userId);
            if (!result) return NotFound();

            return Ok();
        }

       
        [HttpDelete("ShiftType")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteShiftType([FromQuery] int id)
        {
            if (id <= 0) return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteShiftTypeAsync(id, userId);
            if (!deleted) return NotFound();

            return NoContent();
        }

    }
}
