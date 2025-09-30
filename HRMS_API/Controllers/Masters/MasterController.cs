using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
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
        public async Task<ActionResult<PagedResult<RoleDto>>> GetRoles(
    [FromQuery] short? id,
    [FromQuery] string? name,
    [FromQuery] int? pageNo,
    [FromQuery] int? pageSize,
    CancellationToken ct)
        {
            AppLogger.Info($"Fetching Roles. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var result = await _masterService.GetRolesAsync(id, name, companyId, pageNo, pageSize, ct);

            if (!result.Items.Any())
            {
                AppLogger.Warn("No roles found for the given criteria.");
                return Ok(new PagedResult<RoleDto>
                {
                    Items = new List<RoleDto>(),
                    TotalCount = 0,
                    PageNo = pageNo ?? 0,
                    PageSize = pageSize ?? 0
                });
            }

            AppLogger.Debug($"Fetched {result.Items.Count()} role(s). TotalCount={result.TotalCount}");

            return Ok(result);
        }



        [Authorize]
        [HttpPost("Roles")]
        public async Task<IActionResult> AddRole([FromQuery] string roleName, CancellationToken ct)
        {
            AppLogger.Info($"Adding new Role: {roleName}");

            if (string.IsNullOrEmpty(roleName))
            {
                AppLogger.Warn("RoleName is null or empty.");
                return BadRequest("RoleName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            await _masterService.AddRoleAsync(roleName, userId, companyId, ct);
            AppLogger.Info($"Role '{roleName}' added successfully by UserId={userId}.");
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("Roles")]
        public async Task<IActionResult> UpdateRole([FromQuery] short id, [FromQuery] string roleName, CancellationToken ct)
        {
            AppLogger.Info($"Updating Role Id={id}, NewName={roleName}");

            if (string.IsNullOrWhiteSpace(roleName))
            {
                AppLogger.Warn("RoleName is null or empty.");
                return BadRequest("RoleName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var result = await _masterService.UpdateRoleAsync(id, roleName, userId, companyId, ct);
            if (!result)
            {
                AppLogger.Warn($"Role Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"Role Id={id} updated successfully by UserId={userId}.");
            return Ok();
        }

        [Authorize]
        [HttpDelete("Roles")]
        public async Task<IActionResult> DeleteRole([FromQuery] short id, CancellationToken ct)
        {
            AppLogger.Info($"Deleting Role Id={id}");

            if (id <= 0)
            {
                AppLogger.Warn("Invalid Role Id for deletion.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var deleted = await _masterService.DeleteRoleAsync(id, userId, ct);
            if (!deleted)
            {
                AppLogger.Warn($"Role Id={id} not found for deletion.");
                return NotFound();
            }

            AppLogger.Info($"Role Id={id} soft-deleted successfully by UserId={userId}.");
            return NoContent();
        }

        [Authorize]
        [HttpGet("countries")]
        public async Task<ActionResult<PagedResult<Country>>> GetCountries(
      [FromQuery] short? id,
      [FromQuery] string? name,
      [FromQuery] int? pageNo,
      [FromQuery] int? pageSize,
      CancellationToken ct)
        {
            AppLogger.Info($"Fetching Countries. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var countries = await _masterService.GetCountriesAsync(id, name, pageNo, pageSize, ct);

            if (!countries.Items.Any())
                AppLogger.Warn("No countries found for the given criteria.");
            else
                AppLogger.Debug($"Fetched {countries.Items.Count()} country records out of {countries.TotalCount}.");

            return Ok(countries);
        }


        [HttpPost("countries")]
        public async Task<IActionResult> AddCountry([FromQuery] string countryName, CancellationToken ct)
        {
            AppLogger.Info($"Adding new Country: {countryName}");

            if (string.IsNullOrEmpty(countryName))
            {
                AppLogger.Warn("CountryName is null or empty.");
                return BadRequest("CountryName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            await _masterService.AddCountryAsync(countryName, userId, ct);
            AppLogger.Info($"Country '{countryName}' added successfully by UserId={userId}.");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("countries")]
        public async Task<IActionResult> UpdateCountry([FromQuery] short id, [FromQuery] string countryName, CancellationToken ct)
        {
            AppLogger.Info($"Updating Country Id={id}, NewName={countryName}");

            if (string.IsNullOrWhiteSpace(countryName))
            {
                AppLogger.Warn("CountryName is null or empty.");
                return BadRequest("CountryName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var result = await _masterService.UpdateCountryAsync(id, countryName, userId, ct);
            if (!result)
            {
                AppLogger.Warn($"Country Id={id} not found for update.");
                return NotFound($"Country with ID {id} not found.");
            }

            AppLogger.Info($"Country Id={id} updated successfully by UserId={userId}.");
            return Ok("Country updated successfully.");
        }

        [HttpDelete("countries")]
        public async Task<IActionResult> DeleteCountry([FromQuery] short id, CancellationToken ct)
        {
            AppLogger.Info($"Deleting Country Id={id}");

            if (id <= 0)
            {
                AppLogger.Warn("Invalid Country Id for deletion.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var deleted = await _masterService.DeleteCountryAsync(id, userId, ct);
            if (!deleted)
            {
                AppLogger.Warn($"Country Id={id} not found for deletion.");
                return NotFound($"Country with ID {id} not found.");
            }

            AppLogger.Info($"Country Id={id} soft-deleted successfully by UserId={userId}.");
            return NoContent();
        }

        [Authorize]
        [HttpGet("states")]
        public async Task<ActionResult<PagedResult<State>>> GetStates(
     [FromQuery] short? id,
     [FromQuery] string? name,
     [FromQuery] int? pageNo,
     [FromQuery] int? pageSize,
     CancellationToken ct)
        {
            AppLogger.Info($"Fetching States. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var states = await _masterService.GetStatesAsync(id, name, pageNo, pageSize, ct);

            if (!states.Items.Any())
            {
                AppLogger.Warn("No states found for the given criteria.");
                return Ok(states); // return empty PagedResult
            }

            AppLogger.Debug($"Fetched {states.Items.Count()} state record(s). TotalCount={states.TotalCount}");

            return Ok(states);
        }

        [Authorize]
        [HttpPost("states")]
        public async Task<IActionResult> AddState([FromQuery] string stateName, CancellationToken ct)
        {
            AppLogger.Info($"Adding new State: {stateName}");

            if (string.IsNullOrEmpty(stateName))
            {
                AppLogger.Warn("StateName is null or empty.");
                return BadRequest("StateName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            await _masterService.AddStateAsync(stateName, userId, ct);
            AppLogger.Info($"State '{stateName}' added successfully by UserId={userId}.");
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("states")]
        public async Task<IActionResult> UpdateState([FromQuery] short id, [FromQuery] string stateName, CancellationToken ct)
        {
            AppLogger.Info($"Updating State Id={id}, NewName={stateName}");

            if (string.IsNullOrWhiteSpace(stateName))
            {
                AppLogger.Warn("StateName is null or empty.");
                return BadRequest("StateName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var result = await _masterService.UpdateStateAsync(id, stateName, userId, ct);
            if (!result)
            {
                AppLogger.Warn($"State Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"State Id={id} updated successfully by UserId={userId}.");
            return Ok();
        }

        [Authorize]
        [HttpDelete("states")]
        public async Task<IActionResult> DeleteState([FromQuery] short id, CancellationToken ct)
        {
            AppLogger.Info($"Deleting State Id={id}");

            if (id <= 0)
            {
                AppLogger.Warn("Invalid State Id for deletion.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var deleted = await _masterService.DeleteStateAsync(id, userId, ct);
            if (!deleted)
            {
                AppLogger.Warn($"State Id={id} not found for deletion.");
                return NotFound();
            }

            AppLogger.Info($"State Id={id} soft-deleted successfully by UserId={userId}.");
            return NoContent();
        }

        [Authorize]
        [HttpGet("cities")]
        public async Task<ActionResult<PagedResult<City>>> GetCities(
     [FromQuery] short? id,
     [FromQuery] string? name,
     [FromQuery] int? pageNo,
     [FromQuery] int? pageSize,
     CancellationToken ct)
        {
            AppLogger.Info($"Fetching Cities. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var cities = await _masterService.GetCitiesAsync(id, name, pageNo, pageSize, ct);

            if (!cities.Items.Any())
            {
                AppLogger.Warn("No cities found for the given criteria.");
                return Ok(cities); // return empty paged result
            }

            AppLogger.Debug($"Fetched {cities.Items.Count()} city record(s). TotalCount={cities.TotalCount}");

            return Ok(cities);
        }


        [Authorize]
        [HttpPost("cities")]
        public async Task<IActionResult> AddCity([FromQuery] string cityName, CancellationToken ct)
        {
            AppLogger.Info($"Adding new City: {cityName}");

            if (string.IsNullOrEmpty(cityName))
            {
                AppLogger.Warn("CityName is null or empty.");
                return BadRequest("CityName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            await _masterService.AddCityAsync(cityName, userId, ct);
            AppLogger.Info($"City '{cityName}' added successfully by UserId={userId}.");
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("cities")]
        public async Task<IActionResult> UpdateCity([FromQuery] short id, [FromQuery] string cityName, CancellationToken ct)
        {
            AppLogger.Info($"Updating City Id={id}, NewName={cityName}");

            if (string.IsNullOrWhiteSpace(cityName))
            {
                AppLogger.Warn("CityName is null or empty.");
                return BadRequest("CityName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var result = await _masterService.UpdateCityAsync(id, cityName, userId, ct);
            if (!result)
            {
                AppLogger.Warn($"City Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"City Id={id} updated successfully by UserId={userId}.");
            return Ok();
        }

        [Authorize]
        [HttpDelete("cities")]
        public async Task<IActionResult> DeleteCity([FromQuery] short id, CancellationToken ct)
        {
            AppLogger.Info($"Deleting City Id={id}");

            if (id <= 0)
            {
                AppLogger.Warn("Invalid City Id for deletion.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var deleted = await _masterService.DeleteCityAsync(id, userId, ct);
            if (!deleted)
            {
                AppLogger.Warn($"City Id={id} not found for deletion.");
                return NotFound();
            }

            AppLogger.Info($"City Id={id} soft-deleted successfully by UserId={userId}.");
            return NoContent();
        }

        [Authorize]
        [HttpGet("departments")]
        public async Task<ActionResult<PagedResult<Department>>> GetDepartments(
     [FromQuery] short? id,
     [FromQuery] string? name,
     [FromQuery] int? pageNo,
     [FromQuery] int? pageSize,
     CancellationToken ct)
        {
            AppLogger.Info($"Fetching Departments. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var departments = await _masterService.GetDepartmentsAsync(companyId, id, name, pageNo, pageSize, ct);

            if (!departments.Items.Any())
            {
                AppLogger.Warn("No departments found for the given criteria.");
                return Ok(departments); // return empty paged result
            }

            AppLogger.Debug($"Fetched {departments.Items.Count()} department record(s). TotalCount={departments.TotalCount}");

            return Ok(departments);
        }

        [HttpPost("departments")]
        public async Task<IActionResult> AddDepartment([FromQuery] string departmentName, CancellationToken ct)
        {
            AppLogger.Info($"Adding new Department: {departmentName}");

            if (string.IsNullOrEmpty(departmentName))
            {
                AppLogger.Warn("DepartmentName is null or empty.");
                return BadRequest("DepartmentName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            await _masterService.AddDepartmentAsync(companyId, departmentName, userId, ct);
            AppLogger.Info($"Department '{departmentName}' added successfully by UserId={userId}.");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("departments")]
        public async Task<IActionResult> UpdateDepartment([FromQuery] short id, [FromQuery] string departmentName, CancellationToken ct)
        {
            AppLogger.Info($"Updating Department Id={id}, NewName={departmentName}");

            if (string.IsNullOrWhiteSpace(departmentName))
            {
                AppLogger.Warn("DepartmentName is null or empty.");
                return BadRequest("DepartmentName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var result = await _masterService.UpdateDepartmentAsync(companyId, id, departmentName, userId, ct);
            if (!result)
            {
                AppLogger.Warn($"Department Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"Department Id={id} updated successfully by UserId={userId}.");
            return Ok();
        }

        [HttpDelete("departments")]
        public async Task<IActionResult> DeleteDepartment([FromQuery] short id, CancellationToken ct)
        {
            AppLogger.Info($"Deleting Department Id={id}");

            if (id <= 0)
            {
                AppLogger.Warn("Invalid Department Id for deletion.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var deleted = await _masterService.DeleteDepartmentAsync(companyId, id, userId, ct);
            if (!deleted)
            {
                AppLogger.Warn($"Department Id={id} not found for deletion.");
                return NotFound();
            }

            AppLogger.Info($"Department Id={id} soft-deleted successfully by UserId={userId}.");
            return NoContent();
        }

        [Authorize]
        [HttpGet("designations")]
        public async Task<ActionResult<PagedResult<Designation>>> GetDesignations(
    [FromQuery] short? id,
    [FromQuery] string? name,
    [FromQuery] int? pageNo,
    [FromQuery] int? pageSize,
    CancellationToken ct)
        {
            AppLogger.Info($"Fetching Designations. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var designations = await _masterService.GetDesignationsAsync(companyId, id, name, pageNo, pageSize, ct);

            if (!designations.Items.Any())
            {
                AppLogger.Warn("No designations found for the given criteria.");
                return Ok(designations); // return empty paged result
            }

            AppLogger.Debug($"Fetched {designations.Items.Count()} designation record(s). TotalCount={designations.TotalCount}");

            return Ok(designations);
        }


        [HttpPost("designations")]
        public async Task<IActionResult> AddDesignation([FromQuery] string designationName, CancellationToken ct)
        {
            AppLogger.Info($"Adding new Designation: {designationName}");

            if (string.IsNullOrEmpty(designationName))
            {
                AppLogger.Warn("DesignationName is null or empty.");
                return BadRequest("DesignationName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            await _masterService.AddDesignationAsync(companyId, designationName, userId, ct);
            AppLogger.Info($"Designation '{designationName}' added successfully by UserId={userId}.");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("designations")]
        public async Task<IActionResult> UpdateDesignation([FromQuery] short id, [FromQuery] string designationName, CancellationToken ct)
        {
            AppLogger.Info($"Updating Designation Id={id}, NewName={designationName}");

            if (string.IsNullOrWhiteSpace(designationName))
            {
                AppLogger.Warn("DesignationName is null or empty.");
                return BadRequest("DesignationName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var result = await _masterService.UpdateDesignationAsync(companyId, id, designationName, userId, ct);
            if (!result)
            {
                AppLogger.Warn($"Designation Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"Designation Id={id} updated successfully by UserId={userId}.");
            return Ok();
        }

        [HttpDelete("designations")]
        public async Task<IActionResult> DeleteDesignation([FromQuery] short id, CancellationToken ct)
        {
            AppLogger.Info($"Deleting Designation Id={id}");

            if (id <= 0)
            {
                AppLogger.Warn("Invalid Designation Id for deletion.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var deleted = await _masterService.DeleteDesignationAsync(companyId, id, userId, ct);
            if (!deleted)
            {
                AppLogger.Warn($"Designation Id={id} not found for deletion.");
                return NotFound();
            }

            AppLogger.Info($"Designation Id={id} deleted successfully by UserId={userId}.");
            return NoContent();
        }

        [Authorize]
        [HttpGet("languages")]
        public async Task<ActionResult<PagedResult<Language>>> GetLanguages(
    [FromQuery] short? id,
    [FromQuery] string? name,
    [FromQuery] int? pageNo,
    [FromQuery] int? pageSize,
    CancellationToken ct)
        {
            AppLogger.Info($"Fetching Languages. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var languages = await _masterService.GetLanguagesAsync(id, name, pageNo, pageSize, ct);

            if (!languages.Items.Any())
            {
                AppLogger.Warn("No languages found for the given criteria.");
                return Ok(languages); // return empty paged result
            }

            AppLogger.Debug($"Fetched {languages.Items.Count()} language record(s). TotalCount={languages.TotalCount}");

            return Ok(languages);
        }


        [HttpPost("languages")]
        public async Task<IActionResult> AddLanguage([FromQuery] string languageName, CancellationToken ct)
        {
            AppLogger.Info($"Adding new Language: {languageName}");

            if (string.IsNullOrEmpty(languageName))
            {
                AppLogger.Warn("LanguageName is null or empty.");
                return BadRequest("LanguageName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            await _masterService.AddLanguageAsync(languageName, userId, ct);
            AppLogger.Info($"Language '{languageName}' added successfully by UserId={userId}.");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("languages")]
        public async Task<IActionResult> UpdateLanguage([FromQuery] short id, [FromQuery] string languageName, CancellationToken ct)
        {
            AppLogger.Info($"Updating Language Id={id}, NewName={languageName}");

            if (string.IsNullOrWhiteSpace(languageName))
            {
                AppLogger.Warn("LanguageName is null or empty.");
                return BadRequest("LanguageName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var result = await _masterService.UpdateLanguageAsync(id, languageName, userId, ct);
            if (!result)
            {
                AppLogger.Warn($"Language Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"Language Id={id} updated successfully by UserId={userId}.");
            return Ok();
        }

        [HttpDelete("languages")]
        public async Task<IActionResult> DeleteLanguage([FromQuery] short id, CancellationToken ct)
        {
            AppLogger.Info($"Deleting Language Id={id}");

            if (id <= 0)
            {
                AppLogger.Warn("Invalid Language Id for deletion.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var deleted = await _masterService.DeleteLanguageAsync(id, userId, ct);
            if (!deleted)
            {
                AppLogger.Warn($"Language Id={id} not found for deletion.");
                return NotFound();
            }

            AppLogger.Info($"Language Id={id} deleted successfully by UserId={userId}.");
            return NoContent();
        }

        [Authorize]
        [HttpGet("teams")]
        public async Task<ActionResult<PagedResult<Team>>> GetTeams(
     [FromQuery] short? id,
     [FromQuery] string? name,
     [FromQuery] int? pageNo,
     [FromQuery] int? pageSize,
     CancellationToken ct)
        {
            AppLogger.Info($"Fetching Teams. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var teams = await _masterService.GetTeamsAsync(companyId, id, name, pageNo, pageSize, ct);

            if (!teams.Items.Any())
            {
                AppLogger.Warn("No teams found for the given criteria.");
                return Ok(teams); // return empty paged result
            }

            AppLogger.Debug($"Fetched {teams.Items.Count()} team(s). TotalCount={teams.TotalCount}");

            return Ok(teams);
        }


        [HttpPost("teams")]
        public async Task<IActionResult> AddTeam([FromQuery] string teamName, CancellationToken ct)
        {
            AppLogger.Info($"Adding new Team: {teamName}");

            if (string.IsNullOrEmpty(teamName))
            {
                AppLogger.Warn("TeamName is null or empty.");
                return BadRequest("TeamName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            await _masterService.AddTeamAsync(companyId, teamName, userId, ct);
            AppLogger.Info($"Team '{teamName}' added successfully by UserId={userId}.");
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("teams")]
        public async Task<IActionResult> UpdateTeam([FromQuery] short id, [FromQuery] string teamName, CancellationToken ct)
        {
            AppLogger.Info($"Updating Team Id={id}, NewName={teamName}");

            if (string.IsNullOrWhiteSpace(teamName))
            {
                AppLogger.Warn("TeamName is null or empty.");
                return BadRequest("TeamName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var result = await _masterService.UpdateTeamAsync(companyId, id, teamName, userId, ct);
            if (!result)
            {
                AppLogger.Warn($"Team Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"Team Id={id} updated successfully by UserId={userId}.");
            return Ok();
        }

        [HttpDelete("teams")]
        public async Task<IActionResult> DeleteTeam([FromQuery] short id, CancellationToken ct)
        {
            AppLogger.Info($"Deleting Team Id={id}");

            if (id <= 0)
            {
                AppLogger.Warn("Invalid Team Id for deletion.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var deleted = await _masterService.DeleteTeamAsync(companyId, id, userId, ct);
            if (!deleted)
            {
                AppLogger.Warn($"Team Id={id} not found for deletion.");
                return NotFound();
            }

            AppLogger.Info($"Team Id={id} deleted successfully by UserId={userId}.");
            return NoContent();
        }


        [HttpGet("Shifts")]
        public async Task<IActionResult> GetShiftList(
     CancellationToken ct,
     int? shiftId = null,
     bool? isActive = null,
     int? pageNo = null,
     int? pageSize = null)
        {
            if (shiftId.HasValue && shiftId <= 0)
            {
                AppLogger.Warn($"Invalid shiftId: {shiftId}");
                return BadRequest("shiftId must be greater than zero.");
            }

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Fetching shifts for UserId={loggedInUserId}, shiftId={shiftId}, isActive={isActive}, PageNo={pageNo}, PageSize={pageSize}");

            PagedResult<ShiftDto> result;

            if (_user.Roles.Contains("Basic User"))
            {
                
                result = await _masterService.GetShiftsAsync(null, true, pageNo, pageSize, ct);
            }
            else
            {
                result = await _masterService.GetShiftsAsync(shiftId, isActive, pageNo, pageSize, ct);
            }

            if (!result.Items.Any())
            {
                AppLogger.Warn("No shifts found for the given criteria.");
                return Ok(result); 
            }

            AppLogger.Info($"Fetched {result.Items.Count()} Shifts. TotalCount={result.TotalCount}");
            return Ok(result);
        }

        [HttpPost("Shifts")]
        public async Task<IActionResult> CreateShiftAsync([FromBody] ShiftInDto dto, CancellationToken ct)
        {
            if (dto == null)
            {
                AppLogger.Warn("ShiftInDto is null.");
                return BadRequest("Invalid input.");
            }

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Creating shift for UserId={userIdFromToken}: {dto.ShiftName}");
            var result = await _masterService.CreateShiftAsync(dto, userIdFromToken, ct);
            AppLogger.Info(result
                ? $"Shift '{dto.ShiftName}' created successfully by UserId={userIdFromToken}"
                : $"Failed to create shift '{dto.ShiftName}' by UserId={userIdFromToken}");

            return result ? Ok("Shift record created successfully.") : StatusCode(500, "Creation failed.");
        }

        [HttpPut("Shifts")]
        public async Task<IActionResult> UpdateShiftAsync([FromBody] ShiftUpdateDto dto, CancellationToken ct)
        {
            if (dto == null)
            {
                AppLogger.Warn("ShiftUpdateDto is null.");
                return BadRequest("Invalid input.");
            }

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Updating shift Id={dto.ShiftId} by UserId={userIdFromToken}");
            var result = await _masterService.UpdateShiftAsync(dto, userIdFromToken, ct);
            AppLogger.Info(result
                ? $"Shift Id={dto.ShiftId} updated successfully by UserId={userIdFromToken}"
                : $"Failed to update shift Id={dto.ShiftId} by UserId={userIdFromToken}");

            return result ? Ok("Shift record updated successfully.") : StatusCode(500, "Update failed.");
        }

        [HttpDelete("Shifts/{id}")]
        public async Task<IActionResult> DeleteShift(int id, [FromQuery] int deletedBy, [FromQuery] string reason, CancellationToken ct)
        {
            if (id <= 0 || deletedBy <= 0)
            {
                AppLogger.Warn($"Invalid parameters for delete. Id={id}, deletedBy={deletedBy}");
                return BadRequest("Invalid id or deletedBy.");
            }

            AppLogger.Info($"Deleting shift Id={id} by UserId={deletedBy} for reason: {reason}");
            var result = await _masterService.DeleteShiftAsync(id, deletedBy, reason, ct);
            AppLogger.Info(result
                ? $"Shift Id={id} deleted successfully by UserId={deletedBy}"
                : $"Failed to delete shift Id={id} by UserId={deletedBy}");

            return result ? Ok("Shift record deleted successfully.") : StatusCode(500, "Delete failed.");
        }


        [Authorize]
        [HttpGet("achievement-types")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<AchievementType>>> GetAchievementTypes(
     [FromQuery] int? id,
     [FromQuery] string? name,
     [FromQuery] int? pageNo,
     [FromQuery] int? pageSize,
     CancellationToken ct)
        {
            AppLogger.Info($"Fetching AchievementTypes. Id={id}, TypeName={name}, PageNo={pageNo}, PageSize={pageSize}");

            var achievementTypes = await _masterService.GetAchievementTypesAsync(id, name, pageNo, pageSize, ct);

            if (!achievementTypes.Items.Any())
            {
                AppLogger.Warn("No AchievementTypes found for the given criteria.");
                return Ok(achievementTypes); 
            }

            AppLogger.Info($"Fetched {achievementTypes.Items.Count()} AchievementTypes. TotalCount={achievementTypes.TotalCount}");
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
            {
                AppLogger.Warn("TypeName is null or empty.");
                return BadRequest("TypeName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Adding achievement type '{typeName}' by UserId={userId}");
            await _masterService.AddAchievementTypeAsync(typeName, userId, ct);
            AppLogger.Info($"Achievement type '{typeName}' added successfully by UserId={userId}");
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
            {
                AppLogger.Warn("TypeName is null or empty for update.");
                return BadRequest("TypeName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Updating achievement type Id={id} to '{typeName}' by UserId={userId}");
            var result = await _masterService.UpdateAchievementTypeAsync(id, typeName, userId, ct);

            if (!result)
            {
                AppLogger.Warn($"Achievement type Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"Achievement type Id={id} updated successfully to '{typeName}' by UserId={userId}");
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
            {
                AppLogger.Warn($"Invalid achievement type Id={id} for delete.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Deleting achievement type Id={id} by UserId={userId}");
            var deleted = await _masterService.DeleteAchievementTypeAsync(id, userId, ct);

            if (!deleted)
            {
                AppLogger.Warn($"Achievement type Id={id} not found for delete.");
                return NotFound();
            }

            AppLogger.Info($"Achievement type Id={id} deleted successfully by UserId={userId}");
            return NoContent();
        }
        [Authorize]
        [HttpGet("menus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<GetMenuDto>>> GetMenus([FromQuery] int? id, CancellationToken ct)
        {
            AppLogger.Info($"Fetching menus. Id={id}");
            var menus = await _masterService.GetMenusAsync(id, ct);
            AppLogger.Info($"Fetched {menus.Count()} menus.");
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
            {
                AppLogger.Warn("MenuName is null or empty.");
                return BadRequest("MenuName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Adding menu '{menuDto.MenuName}' by UserId={userId}");
            await _masterService.AddMenuAsync(menuDto, userId, ct);
            AppLogger.Info($"Menu '{menuDto.MenuName}' added successfully by UserId={userId}");
            return StatusCode(StatusCodes.Status201Created);
        }
        [Authorize]
        [HttpGet("allmenus")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllMenus([FromQuery] int? menuId, CancellationToken ct)
        {
            AppLogger.Info($"Fetching menus. MenuId={menuId?.ToString() ?? "null"}");

            var menus = await _masterService.GetMenusAsyncs(menuId, ct);

            if (menus == null || !menus.Any())
            {
                AppLogger.Warn("No menus found.");
                return NotFound("No menus found.");
            }

            return Ok(menus);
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
            {
                AppLogger.Warn("MenuName is null or empty for update.");
                return BadRequest("MenuName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Updating menu Id={id} to '{menuDto.MenuName}' by UserId={userId}");
            var result = await _masterService.UpdateMenuAsync(id, menuDto, userId, ct);

            if (!result)
            {
                AppLogger.Warn($"Menu Id={id} not found for update.");
                return NotFound($"Menu with ID {id} not found.");
            }

            AppLogger.Info($"Menu Id={id} updated successfully to '{menuDto.MenuName}' by UserId={userId}");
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
            {
                AppLogger.Warn($"Invalid menu Id={id} for delete.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Deleting menu Id={id} by UserId={userId}");
            var deleted = await _masterService.DeleteMenuAsync(id, userId, ct);

            if (!deleted)
            {
                AppLogger.Warn($"Menu Id={id} not found for delete.");
                return NotFound();
            }

            AppLogger.Info($"Menu Id={id} deleted successfully by UserId={userId}");
            return NoContent();
        }

      

            [HttpGet("MenuTransactions")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<ActionResult<IEnumerable<MenuTransactionResponseDto>>> GetMenuTransactions(
                [FromQuery] long? id,
                [FromQuery] short? roleId,
                CancellationToken ct)
            {
                AppLogger.Info($"Fetching menu transactions. Id={id}, RoleId={roleId}");
                var menuTransactions = await _masterService.GetMenuTransactionsAsync(id, roleId, ct);
                AppLogger.Info($"Fetched {menuTransactions.Count()} menu transactions.");
                return Ok(menuTransactions);
            }

            [HttpPost("MenuTransactions")]
            [ProducesResponseType(StatusCodes.Status201Created)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<IActionResult> AddMenuTransaction([FromBody] MenuTransactionInDto dto, CancellationToken ct)
            {
                if (dto == null)
                {
                    AppLogger.Warn("Invalid menu transaction data.");
                    return BadRequest("Invalid menu transaction data.");
                }

                var userId = _user.UserIdInt();
                if (userId <= 0)
                {
                    AppLogger.Warn("Invalid or missing User ID in token.");
                    return Unauthorized("Invalid or missing User ID in token.");
                }

                AppLogger.Info($"Adding menu transaction for RoleId={dto.RoleId} by UserId={userId}");
                await _masterService.AddMenuTransactionAsync(dto, userId, ct);
                AppLogger.Info($"Menu transaction added successfully for RoleId={dto.RoleId} by UserId={userId}");
                return StatusCode(StatusCodes.Status201Created);
            }

            [HttpPut("MenuTransactions")]
            [ProducesResponseType(StatusCodes.Status200OK)]
            [ProducesResponseType(StatusCodes.Status400BadRequest)]
            [ProducesResponseType(StatusCodes.Status404NotFound)]
            [ProducesResponseType(StatusCodes.Status500InternalServerError)]
            public async Task<IActionResult> UpdateMenuTransaction([FromQuery] short id, [FromBody] MenuTransactionInDto dto, CancellationToken ct)
            {
                if (dto == null)
                {
                    AppLogger.Warn("Invalid menu transaction data for update.");
                    return BadRequest("Invalid menu transaction data.");
                }

                var userId = _user.UserIdInt();
                if (userId <= 0)
                {
                    AppLogger.Warn("Invalid or missing User ID in token.");
                    return Unauthorized("Invalid or missing User ID in token.");
                }

                AppLogger.Info($"Updating menu transaction Id={id} by UserId={userId}");
                var result = await _masterService.UpdateMenuTransactionAsync(id, dto, userId, ct);

                if (!result)
                {
                    AppLogger.Warn($"Menu transaction Id={id} not found for update.");
                    return NotFound();
                }

                AppLogger.Info($"Menu transaction Id={id} updated successfully by UserId={userId}");
                return Ok();
           }
        

        [Authorize]
        [HttpDelete("MenuTransactions")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMenuTransaction([FromQuery] long id, CancellationToken ct)
        {
            if (id <= 0)
            {
                AppLogger.Warn($"Invalid menu transaction Id={id} for delete.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Deleting menu transaction Id={id} by UserId={userId}");
            var deleted = await _masterService.DeleteMenuTransactionAsync(id, userId, ct);

            if (!deleted)
            {
                AppLogger.Warn($"Menu transaction Id={id} not found for delete.");
                return NotFound();
            }

            AppLogger.Info($"Menu transaction Id={id} deleted successfully by UserId={userId}");
            return NoContent();
        }


        [HttpGet("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<MasterMetaDto>>> GetMasterMeta(
      [FromQuery] short? id,
      [FromQuery] string? name,
      [FromQuery] int? pageNo,
      [FromQuery] int? pageSize,
      CancellationToken ct)
        {
            AppLogger.Info($"Fetching MasterMeta. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var result = await _masterService.GetMasterMetaAsync(id, name, pageNo, pageSize, ct);

            AppLogger.Info($"Fetched {result.Items.Count()} MasterMeta records out of {result.TotalCount}");

            return Ok(result);
        }

        [HttpPost("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMasterMeta([FromQuery] string masterName, [FromQuery] string? columnName, [FromQuery] string? endpointName, string? columnId, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(masterName))
            {
                AppLogger.Warn("MasterName is null or empty for AddMasterMeta.");
                return BadRequest("MasterName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var dto = new MasterMetaInDto { MasterName = masterName, ColumnName = columnName, EndpointName = endpointName };

            AppLogger.Info($"Adding MasterMeta '{masterName}' by UserId={userId}");
            await _masterService.AddMasterMetaAsync(dto, userId, ct);
            AppLogger.Info($"MasterMeta '{masterName}' added successfully by UserId={userId}");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateMasterMeta([FromQuery] short id, [FromQuery] string masterName, [FromQuery] string? columnName, [FromQuery] string? endpointName, string? columnId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(masterName))
            {
                AppLogger.Warn("MasterName is null or empty for UpdateMasterMeta.");
                return BadRequest("MasterName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var dto = new MasterMetaInDto { MasterName = masterName, ColumnName = columnName, EndpointName = endpointName };

            AppLogger.Info($"Updating MasterMeta Id={id} to '{masterName}' by UserId={userId}");
            var result = await _masterService.UpdateMasterMetaAsync(id, dto, userId, ct);

            if (!result)
            {
                AppLogger.Warn($"MasterMeta Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"MasterMeta Id={id} updated successfully to '{masterName}' by UserId={userId}");
            return Ok();
        }

        [HttpDelete("MasterMeta")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMasterMeta([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0)
            {
                AppLogger.Warn($"Invalid MasterMeta Id={id} for delete.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Deleting MasterMeta Id={id} by UserId={userId}");
            var deleted = await _masterService.DeleteMasterMetaAsync(id, userId, ct);

            if (!deleted)
            {
                AppLogger.Warn($"MasterMeta Id={id} not found for delete.");
                return NotFound();
            }

            AppLogger.Info($"MasterMeta Id={id} deleted successfully by UserId={userId}");
            return NoContent();
        }

        [HttpGet("ShiftType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<ShiftType>>> GetShiftTypes(
     [FromQuery] int? id,
     [FromQuery] string? name,
     [FromQuery] int? pageNo,
     [FromQuery] int? pageSize,
     CancellationToken ct)
        {
            AppLogger.Info($"Fetching ShiftTypes. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var result = await _masterService.GetShiftTypesAsync(id, name, pageNo, pageSize, ct);

            AppLogger.Info($"Fetched {result.Items.Count()} ShiftTypes out of {result.TotalCount}");

            return Ok(result);
        }

        [HttpPost("ShiftType")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddShiftType([FromQuery] string shiftTypeName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(shiftTypeName))
            {
                AppLogger.Warn("ShiftTypeName is null or empty for AddShiftType.");
                return BadRequest("ShiftTypeName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Adding ShiftType '{shiftTypeName}' by UserId={userId}");
            await _masterService.AddShiftTypeAsync(shiftTypeName, userId, ct);
            AppLogger.Info($"ShiftType '{shiftTypeName}' added successfully by UserId={userId}");

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("ShiftType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateShiftType([FromQuery] int id, [FromQuery] string shiftTypeName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(shiftTypeName))
            {
                AppLogger.Warn("ShiftTypeName is null or empty for UpdateShiftType.");
                return BadRequest("ShiftTypeName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Updating ShiftType Id={id} to '{shiftTypeName}' by UserId={userId}");
            var result = await _masterService.UpdateShiftTypeAsync(id, shiftTypeName, userId, ct);

            if (!result)
            {
                AppLogger.Warn($"ShiftType Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"ShiftType Id={id} updated successfully to '{shiftTypeName}' by UserId={userId}");
            return Ok();
        }

        [HttpDelete("ShiftType")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteShiftType([FromQuery] int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                AppLogger.Warn($"Invalid ShiftType Id={id} for delete.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            AppLogger.Info($"Deleting ShiftType Id={id} by UserId={userId}");
            var deleted = await _masterService.DeleteShiftTypeAsync(id, userId, ct);

            if (!deleted)
            {
                AppLogger.Warn($"ShiftType Id={id} not found for delete.");
                return NotFound();
            }

            AppLogger.Info($"ShiftType Id={id} deleted successfully by UserId={userId}");
            return NoContent();
        }

        [Authorize]
        [HttpGet("ApproveCheckLists")]
        public async Task<ActionResult<PagedResult<ApproveCheckListDto>>> GetApproveCheckLists(
    [FromQuery] short? id,
    [FromQuery] string? name,
    [FromQuery] int? pageNo,
    [FromQuery] int? pageSize,
    CancellationToken ct)
        {
            AppLogger.Info($"Fetching ApproveCheckLists. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var result = await _masterService.GetApproveCheckListsAsync(id, name, companyId, pageNo, pageSize, ct);

            if (!result.Items.Any())
            {
                AppLogger.Warn("No ApproveCheckLists found for the given criteria.");
                return Ok(new PagedResult<ApproveCheckListDto>
                {
                    Items = new List<ApproveCheckListDto>(),
                    TotalCount = 0,
                    PageNo = pageNo ?? 0,
                    PageSize = pageSize ?? 0
                });
            }

            AppLogger.Debug($"Fetched {result.Items.Count()} ApproveCheckList(s). TotalCount={result.TotalCount}");

            return Ok(result);
        }

        [Authorize]
        [HttpPost("ApproveCheckLists")]
        public async Task<IActionResult> AddApproveCheckList(
            [FromQuery] string checkListName,
           
            CancellationToken ct)
        {
            AppLogger.Info($"Adding new ApproveCheckList: {checkListName}");

            if (string.IsNullOrEmpty(checkListName))
            {
                AppLogger.Warn("CheckListName is null or empty.");
                return BadRequest("CheckListName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            await _masterService.AddApproveCheckListAsync(checkListName, userId, companyId, ct);

            AppLogger.Info($"ApproveCheckList '{checkListName}' added successfully by UserId={userId}.");
            return StatusCode(StatusCodes.Status201Created);
        }

        [Authorize]
        [HttpPut("ApproveCheckLists")]
        public async Task<IActionResult> UpdateApproveCheckList(
            [FromQuery] short id,
            [FromQuery] string checkListName,
           
            CancellationToken ct)
        {
            AppLogger.Info($"Updating ApproveCheckList Id={id}, NewName={checkListName}");

            if (string.IsNullOrWhiteSpace(checkListName))
            {
                AppLogger.Warn("CheckListName is null or empty.");
                return BadRequest("CheckListName should not be null or empty.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var companyIdClaim = User.FindFirst("companyid")?.Value;
            if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid companyId))
            {
                AppLogger.Warn("Invalid or missing Company ID in token.");
                return Unauthorized("Invalid or missing Company ID in token.");
            }

            var result = await _masterService.UpdateApproveCheckListAsync(id, checkListName, userId, companyId, ct);
            if (!result)
            {
                AppLogger.Warn($"ApproveCheckList Id={id} not found for update.");
                return NotFound();
            }

            AppLogger.Info($"ApproveCheckList Id={id} updated successfully by UserId={userId}.");
            return Ok();
        }

        [Authorize]
        [HttpDelete("ApproveCheckLists")]
        public async Task<IActionResult> DeleteApproveCheckList([FromQuery] short id, CancellationToken ct)
        {
            AppLogger.Info($"Deleting ApproveCheckList Id={id}");

            if (id <= 0)
            {
                AppLogger.Warn("Invalid ApproveCheckList Id for deletion.");
                return BadRequest("Id must be greater than 0.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
            {
                AppLogger.Warn("Invalid or missing User ID in token.");
                return Unauthorized("Invalid or missing User ID in token.");
            }

            var deleted = await _masterService.DeleteApproveCheckListAsync(id, userId, ct);
            if (!deleted)
            {
                AppLogger.Warn($"ApproveCheckList Id={id} not found for deletion.");
                return NotFound();
            }

            AppLogger.Info($"ApproveCheckList Id={id} soft-deleted successfully by UserId={userId}.");
            return NoContent();
        }



    }
}
