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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles([FromQuery] short? id, [FromQuery] string? name, CancellationToken ct)
        {
            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var roles = await _masterService.GetRolesAsync(id, name, companyId, ct);
            return Ok(roles);
        }


        [Authorize]
        [HttpPost("Roles")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddRole([FromQuery] string roleName, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(roleName))
                return BadRequest("RoleName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            await _masterService.AddRoleAsync(roleName, userId, companyId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("Roles")]
        public async Task<IActionResult> UpdateRole([FromQuery] short id, [FromQuery] string roleName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return BadRequest("RoleName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var result = await _masterService.UpdateRoleAsync(id, roleName, userId, companyId, ct);
            if (!result) return NotFound();

            return Ok();
        }


        [Authorize]
        [HttpDelete("Roles")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteRole([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteRoleAsync(id, userId, ct);
            if (!deleted) return NotFound();

            return NoContent();
        }



        [HttpGet("countries")]
        [ProducesResponseType(typeof(IEnumerable<Country>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<Country>>> GetCountries(
            [FromQuery] short? id,
            [FromQuery] string? name,
            CancellationToken ct)
        {
            var countries = await _masterService.GetCountriesAsync(id, name, ct);
            return Ok(countries);
        }

        [HttpPost("countries")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCountry(
            [FromQuery] string countryName,
            CancellationToken ct)
        {
            if (string.IsNullOrEmpty(countryName))
                return BadRequest("CountryName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddCountryAsync(countryName, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("countries")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCountry(
            [FromQuery] short id,
            [FromQuery] string countryName,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                return BadRequest("CountryName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateCountryAsync(id, countryName, userId, ct);
            if (!result)
                return NotFound($"Country with ID {id} not found.");

            return Ok("Country updated successfully.");
        }

        [HttpDelete("countries")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCountry(
            [FromQuery] short id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteCountryAsync(id, userId, ct);
            if (!deleted)
                return NotFound($"Country with ID {id} not found.");

            return NoContent();
        }
        [Authorize]
        [HttpGet("states")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<State>>> GetStates(
      [FromQuery] short? id,
      [FromQuery] string? name,
      CancellationToken ct)
        {
            var states = await _masterService.GetStatesAsync(id, name, ct);
            return Ok(states);
        }

        [Authorize]
        [HttpPost("states")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddState(
            [FromQuery] string stateName,
            CancellationToken ct)
        {
            if (string.IsNullOrEmpty(stateName))
                return BadRequest("StateName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddStateAsync(stateName, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("states")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateState(
            [FromQuery] short id,
            [FromQuery] string stateName,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(stateName))
                return BadRequest("StateName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateStateAsync(id, stateName, userId, ct);
            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [HttpDelete("states")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteState(
            [FromQuery] short id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteStateAsync(id, userId, ct);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [Authorize]
        [HttpGet("cities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<City>>> GetCities(
      [FromQuery] short? id,
      [FromQuery] string? name,
      CancellationToken ct)
        {
            var cities = await _masterService.GetCitiesAsync(id, name, ct);
            return Ok(cities);
        }

        [Authorize]
        [HttpPost("cities")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCity(
            [FromQuery] string cityName,
            CancellationToken ct)
        {
            if (string.IsNullOrEmpty(cityName))
                return BadRequest("CityName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddCityAsync(cityName, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("cities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCity(
            [FromQuery] short id,
            [FromQuery] string cityName,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                return BadRequest("CityName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateCityAsync(id, cityName, userId, ct);
            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [HttpDelete("cities")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCity(
            [FromQuery] short id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteCityAsync(id, userId, ct);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpGet("departments")]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartments(
     [FromQuery] short? id,
     [FromQuery] string? name,
     CancellationToken ct)
        {
            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var departments = await _masterService.GetDepartmentsAsync(companyId, id, name, ct);
            return Ok(departments);
        }

        [HttpPost("departments")]
        public async Task<IActionResult> AddDepartment([FromQuery] string departmentName, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(departmentName))
                return BadRequest("DepartmentName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            await _masterService.AddDepartmentAsync(companyId, departmentName, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("departments")]
        public async Task<IActionResult> UpdateDepartment(
            [FromQuery] short id,
            [FromQuery] string departmentName,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
                return BadRequest("DepartmentName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var result = await _masterService.UpdateDepartmentAsync(companyId, id, departmentName, userId, ct);
            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("departments")]
        public async Task<IActionResult> DeleteDepartment([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var deleted = await _masterService.DeleteDepartmentAsync(companyId, id, userId, ct);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [Authorize]
        [HttpGet("designations")]
        public async Task<ActionResult<IEnumerable<Designation>>> GetDesignations(
 [FromQuery] short? id,
 [FromQuery] string? name,
 CancellationToken ct)
        {
            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var designations = await _masterService.GetDesignationsAsync(companyId, id, name, ct);
            return Ok(designations);
        }

        [HttpPost("designations")]
        public async Task<IActionResult> AddDesignation(
            [FromQuery] string designationName,
            CancellationToken ct)
        {
            if (string.IsNullOrEmpty(designationName))
                return BadRequest("DesignationName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            await _masterService.AddDesignationAsync(companyId, designationName, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("designations")]
        public async Task<IActionResult> UpdateDesignation(
            [FromQuery] short id,
            [FromQuery] string designationName,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(designationName))
                return BadRequest("DesignationName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var result = await _masterService.UpdateDesignationAsync(companyId, id, designationName, userId, ct);
            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("designations")]
        public async Task<IActionResult> DeleteDesignation(
            [FromQuery] short id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var deleted = await _masterService.DeleteDesignationAsync(companyId, id, userId, ct);
            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [Authorize]
      

            [HttpGet("languages")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<ActionResult<IEnumerable<Language>>> GetLanguages(
                [FromQuery] short? id,
                [FromQuery] string? name,
                CancellationToken ct)
            {
                var languages = await _masterService.GetLanguagesAsync(id, name, ct);
                return Ok(languages);
            }

            [HttpPost("languages")]
            [ProducesResponseType(StatusCodes.Status201Created)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status409Conflict)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<IActionResult> AddLanguage(
                [FromQuery] string languageName,
                CancellationToken ct)
            {
                if (string.IsNullOrEmpty(languageName))
                    return BadRequest("LanguageName should not be null or empty.");

                if (!int.TryParse(_user.UserId, out int userId))
                    return Unauthorized("Invalid or missing User ID in token.");

                await _masterService.AddLanguageAsync(languageName, userId, ct);
                return StatusCode(StatusCodes.Status201Created);
            }

            [HttpPut("languages")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<IActionResult> UpdateLanguage(
                [FromQuery] short id,
                [FromQuery] string languageName,
                CancellationToken ct)
            {
                if (string.IsNullOrWhiteSpace(languageName))
                    return BadRequest("LanguageName should not be null or empty.");

                if (!int.TryParse(_user.UserId, out int userId))
                    return Unauthorized("Invalid or missing User ID in token.");

                var result = await _masterService.UpdateLanguageAsync(id, languageName, userId, ct);
                if (!result)
                    return NotFound();

                return Ok();
            }

            [HttpDelete("languages")]
            [ProducesResponseType(StatusCodes.Status204NoContent)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<IActionResult> DeleteLanguage(
                [FromQuery] short id,
                CancellationToken ct)
            {
                if (id <= 0)
                    return BadRequest("Id must be greater than 0.");

                if (!int.TryParse(_user.UserId, out int userId))
                    return Unauthorized("Invalid or missing User ID in token.");

                var deleted = await _masterService.DeleteLanguageAsync(id, userId, ct);
                if (!deleted)
                    return NotFound();

                return NoContent();
            }

        [Authorize]
        [HttpGet("teams")]
        public async Task<ActionResult<IEnumerable<Team>>> GetTeams([FromQuery] short? id, [FromQuery] string? name, CancellationToken ct)
        {
            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var teams = await _masterService.GetTeamsAsync(companyId, id, name, ct);
            return Ok(teams);
        }

        [Authorize]
        [HttpPost("teams")]
        public async Task<IActionResult> AddTeam([FromQuery] string teamName, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(teamName))
                return BadRequest("TeamName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");
            await _masterService.AddTeamAsync(companyId, teamName, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("teams")]
        public async Task<IActionResult> UpdateTeam([FromQuery] short id, [FromQuery] string teamName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                return BadRequest("TeamName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var result = await _masterService.UpdateTeamAsync(companyId, id, teamName, userId, ct);
            if (!result)
                return NotFound();

            return Ok();
        }

        [Authorize]
        [HttpDelete("teams")]
        public async Task<IActionResult> DeleteTeam([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
                return Unauthorized("Invalid or missing Company ID in token.");

            var deleted = await _masterService.DeleteTeamAsync(companyId, id, userId, ct);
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
        public async Task<ActionResult<IEnumerable<AchievementType>>> GetAchievementTypes(
      [FromQuery] int? id,
      [FromQuery] string? typeName,
      CancellationToken ct)
        {
            var achievementTypes = await _masterService.GetAchievementTypesAsync(id, typeName, ct);
            return Ok(achievementTypes);
        }

        [Authorize]
        [HttpPost("achievement-types")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddAchievementType(
            [FromQuery] string typeName,
            CancellationToken ct)
        {
            if (string.IsNullOrEmpty(typeName))
                return BadRequest("TypeName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddAchievementTypeAsync(typeName, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("achievement-types")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAchievementType(
            [FromQuery] int id,
            [FromQuery] string typeName,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return BadRequest("TypeName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateAchievementTypeAsync(id, typeName, userId, ct);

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
        public async Task<IActionResult> DeleteAchievementType(
            [FromQuery] int id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteAchievementTypeAsync(id, userId, ct);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [Authorize]
        [HttpGet("menus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<GetMenuDto>>> GetMenus([FromQuery] int? id, CancellationToken ct)
        {
            var menus = await _masterService.GetMenusAsync(id, ct);
            return Ok(menus);
        }

        [Authorize]
        [HttpPost("menus")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMenu([FromBody] MenuDto menuDto, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
                return BadRequest("MenuName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddMenuAsync(menuDto, userId, ct);

            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("menus/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateMenu(int id, [FromBody] MenuDto menuDto, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
                return BadRequest("MenuName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateMenuAsync(id, menuDto, userId, ct);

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
        public async Task<IActionResult> DeleteMenu([FromQuery] int id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteMenuAsync(id, userId, ct);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [Authorize]
        [HttpGet("MenuTransactions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MenuTransactionDtos>>> GetMenuTransactions(
      [FromQuery] long? id,
      [FromQuery] short? roleId,
      CancellationToken ct)
        {
            var menuTransactions = await _masterService.GetMenuTransactionsAsync(id, roleId, ct);
            return Ok(menuTransactions);
        }

        [Authorize]
        [HttpPost("MenuTransactions")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMenuTransaction(
            [FromBody] MenuTransactionDto menuTransactionDto,
            CancellationToken ct)
        {
            if (menuTransactionDto == null)
                return BadRequest("Invalid menu transaction data.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddMenuTransactionAsync(menuTransactionDto, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("MenuTransactions")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateMenuTransaction(
            [FromQuery] long id,
            [FromBody] MenuTransactionDto menuTransactionDto,
            CancellationToken ct)
        {
            if (menuTransactionDto == null)
                return BadRequest("Invalid menu transaction data.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateMenuTransactionAsync(id, menuTransactionDto, userId, ct);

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
        public async Task<IActionResult> DeleteMenuTransaction(
            [FromQuery] long id,
            CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteMenuTransactionAsync(id, userId, ct);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpGet("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MasterMetaDto>>> GetMasterMeta([FromQuery] short? id, [FromQuery] string? name, CancellationToken ct)
        {
            var masters = await _masterService.GetMasterMetaAsync(id, name, ct);
            return Ok(masters);
        }

        [HttpPost("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMasterMeta([FromQuery] string masterName, [FromQuery] string? columnName, [FromQuery] string? endpointName, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(masterName))
                return BadRequest("MasterName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var dto = new MasterMetaInDto
            {
                MasterName = masterName,
                ColumnName = columnName,
                EndpointName = endpointName
            };

            await _masterService.AddMasterMetaAsync(dto, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateMasterMeta([FromQuery] short id, [FromQuery] string masterName, [FromQuery] string? columnName, [FromQuery] string? endpointName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(masterName))
                return BadRequest("MasterName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var dto = new MasterMetaInDto
            {
                MasterName = masterName,
                ColumnName = columnName,
                EndpointName = endpointName
            };

            var result = await _masterService.UpdateMasterMetaAsync(id, dto, userId, ct);
            if (!result) return NotFound();

            return Ok();
        }

        [HttpDelete("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMasterMeta([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var deleted = await _masterService.DeleteMasterMetaAsync(id, userId, ct);
            if (!deleted) return NotFound();

            return NoContent();
        }

        [HttpGet("ShiftType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<ShiftType>>> GetShiftTypes(
     [FromQuery] int? id,
     [FromQuery] string? name,
     CancellationToken ct)
        {
            var shifts = await _masterService.GetShiftTypesAsync(id, name, ct);
            return Ok(shifts);
        }

        // POST api/ShiftType
        [HttpPost("ShiftType")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddShiftType(
            [FromQuery] string shiftTypeName,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(shiftTypeName))
                return BadRequest("ShiftTypeName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            await _masterService.AddShiftTypeAsync(shiftTypeName, userId, ct);
            return StatusCode(StatusCodes.Status201Created);
        }

        // PUT api/ShiftType
        [HttpPut("ShiftType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateShiftType(
            [FromQuery] int id,
            [FromQuery] string shiftTypeName,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(shiftTypeName))
                return BadRequest("ShiftTypeName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var result = await _masterService.UpdateShiftTypeAsync(id, shiftTypeName, userId, ct);
            if (!result) return NotFound();

            return Ok();
        }

        // DELETE api/ShiftType
        [HttpDelete("ShiftType")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteShiftType(
    [FromQuery] int id,
    CancellationToken ct)
        {
            if (id <= 0) return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            // Service must return Task<bool>
            bool deleted = await _masterService.DeleteShiftTypeAsync(id, userId, ct);
            if (!deleted) return NotFound();

            return NoContent();
        }



    }
}
