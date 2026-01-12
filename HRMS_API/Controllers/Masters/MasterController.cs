using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Configuration;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.DTOs.RateLimiting;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System.ComponentModel.Design;
using System.Security;
using System.Security.Claims;
using static HRMS_Infrastructure.Repository.Masters.MasterRepo;

namespace HRMS_API.Controllers.Masters
{
    /// <summary>
    /// Controller for managing master data such as roles, countries, states, cities, departments, designations, and more.
    /// Provides endpoints for CRUD operations and supports filtering, pagination, and authorization.
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly IMasterService _masterService;
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;
        /// <summary>
        /// Initializes a new instance of the <see cref="MasterController"/> class.
        /// </summary>
        /// <param name="roleService">Service for managing master data.</param>
        /// <param name="user">Current user accessor for retrieving user information.</param>
        /// <param name="options">Permission settings for authorization checks.</param>
        public MasterController(IMasterService roleService, CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _masterService = roleService;
            _user = user;
            _options = options.Value;
        }
        /// <summary>
        /// Get Roles for dropdown and Super Admin
        /// </summary>
        [Authorize]
        [HttpGet("Roles")]
        public async Task<ActionResult<PagedResult<RoleDto>>> GetRoles(
     [FromQuery] short? id,
     [FromQuery] string? name,
     [FromQuery] int? pageNo,
     [FromQuery] int? pageSize,
     [FromQuery] string? sortOrder,
     [FromQuery] Guid? companyId, // optional, but mandatory for SuperAdmin
     CancellationToken ct)
        {
            AppLogger.Info($"Fetching Roles. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}, SortOrder={sortOrder}, CompanyId={companyId}");

            // Extract role from token
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;

           
            if (isSuperAdmin)
            {
                if (!companyId.HasValue || companyId.Value == Guid.Empty)
                {
                    AppLogger.Warn("SuperAdmin must specify a valid companyId in the query.");
                    return BadRequest("SuperAdmin must specify a valid companyId in the query.");
                }

                resolvedCompanyId = companyId.Value;
                AppLogger.Info($"SuperAdmin using provided companyId: {resolvedCompanyId}");
            }
            else
            {
                
                //if (companyId.HasValue)
                //{
                //    AppLogger.Warn($"Non-SuperAdmin user tried to fetch roles with companyId: {companyId}");
                //    return Forbid("You are not allowed to specify companyId.");
                //}

               
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID in token.");
                }

                AppLogger.Info($"Using companyId from token: {resolvedCompanyId}");
            }

            var result = await _masterService.GetRolesAsync(id, name, resolvedCompanyId, sortOrder, pageNo, pageSize, ct);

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




        /// <summary>
        /// Add Roles by Super Admin
        /// </summary>
        [Authorize]
        [HttpPost("Roles")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddRole(
       [FromQuery] string roleName,
       [FromQuery] Guid? companyId,
       CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return BadRequest("RoleName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            var isSuperAdminUser = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);
            Guid resolvedCompanyId;

            if (isSuperAdminUser)
            {
                if (!companyId.HasValue || companyId.Value == Guid.Empty)
                    return BadRequest("SuperAdmin must specify a valid companyId.");

                resolvedCompanyId = companyId.Value;
            }
            else
            {
                if (companyId.HasValue)
                    return Forbid("You are not allowed to specify companyId.");

                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");
            }

            await _masterService.AddRoleAsync(
                roleName.Trim(),
                userId,
                resolvedCompanyId,
                false, // Always false
                ct
            );

            AppLogger.Info($"Role '{roleName}' added successfully by UserId={userId} for CompanyId={resolvedCompanyId}.");
            return StatusCode(StatusCodes.Status201Created);
        }
        /// <summary>
        /// Update Roles by Super Admin
        /// </summary>
        [Authorize]
        [HttpPut("Roles")]
        [EnableRateLimiting(PolicyNames.FixedPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateRole(
     [FromQuery] short id,
     [FromQuery] string roleName,
     CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Invalid RoleId.");

            if (string.IsNullOrWhiteSpace(roleName))
                return BadRequest("RoleName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            bool isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);
            Guid? companyId = null;

            if (!isSuperAdmin)
            {
                if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                    throw new SecurityException("You do not have permission.");

                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid parsedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");

                companyId = parsedCompanyId;
            }

            var result = await _masterService.UpdateRoleAsync(
                id,
                roleName.Trim(),
                userId,
                companyId,
                isSuperAdmin,
                ct
            );

            if (!result)
                return NotFound($"Role with Id={id} not found.");

            AppLogger.Info($"Role Id={id} updated successfully by UserId={userId} (SuperAdmin={isSuperAdmin}).");
            return Ok("Role updated successfully.");
        }



        /// <summary>
        /// Delete Roles by Super Admin
        /// </summary>
        [Authorize]
        [HttpDelete("Roles")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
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

            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            if (!isSuperAdmin)
            {
               
                if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                    throw new SecurityException("You do not have permission to delete roles.");
            }
            else
            {
                AppLogger.Info($"SuperAdmin detected (UserId={userId}) — skipping company-based restrictions.");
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

        /// <summary>
        /// Get certificate by Own User as well as HR use
        /// </summary>
        [Authorize]
        [HttpGet("countries")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<CountryDto>>> GetCountries(
         [FromQuery] short? id,
         [FromQuery] string? name,
         [FromQuery] int? pageNo,
         [FromQuery] int? pageSize,
         [FromQuery] string? sortOrder,  
        CancellationToken ct)
        {
            AppLogger.Info($"Fetching Countries. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}, SortOrder={sortOrder}");

            var countries = await _masterService.GetCountriesAsync(id, name, pageNo, pageSize, sortOrder ?? "asc", ct);

            if (!countries.Items.Any())
                AppLogger.Warn("No countries found for the given criteria.");
            else
                AppLogger.Debug($"Fetched {countries.Items.Count()} country records out of {countries.TotalCount}.");

            return Ok(countries);
        }


        /// <summary>
        /// Add Countries by SuperAdmin
        /// </summary>
        [HttpPost("countries")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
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
            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            await _masterService.AddCountryAsync(countryName, userId, ct);
            AppLogger.Info($"Country '{countryName}' added successfully by UserId={userId}.");
            return StatusCode(StatusCodes.Status201Created);
        }
        /// <summary>
        /// Update countries by Super Admin
        /// </summary>
        [HttpPut("countries")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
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
            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _masterService.UpdateCountryAsync(id, countryName, userId, ct);
            if (!result)
            {
                AppLogger.Warn($"Country Id={id} not found for update.");
                return NotFound($"Country with ID {id} not found.");
            }

            AppLogger.Info($"Country Id={id} updated successfully by UserId={userId}.");
            return Ok("Country updated successfully.");
        }
        /// <summary>
        /// Delete Countries by Super Admin
        /// </summary>
        [HttpDelete("countries")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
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
            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var deleted = await _masterService.DeleteCountryAsync(id, userId, ct);
            if (!deleted)
            {
                AppLogger.Warn($"Country Id={id} not found for deletion.");
                return NotFound($"Country with ID {id} not found.");
            }

            AppLogger.Info($"Country Id={id} soft-deleted successfully by UserId={userId}.");
            return NoContent();
        }

        /// <summary>
        /// Get all states with optional filters and pagination
        /// </summary>
        [Authorize]
        [HttpGet("states")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<StateDto>>> GetStates(
         [FromQuery] short? stateId,
         [FromQuery] string? name,
         [FromQuery] short? countryId,
         [FromQuery] int? pageNo,
         [FromQuery] int? pageSize,
         [FromQuery] string? sortOrder, 
         CancellationToken ct)
        {
            AppLogger.Info($"[Controller] Fetching States. StateId={stateId}, Name={name}, CountryId={countryId}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var states = await _masterService.GetStatesAsync(stateId, name, countryId, pageNo, pageSize, sortOrder ?? "asc", ct);

            if (states == null || !states.Items.Any())
                return NotFound("No states found for the given criteria.");

            return Ok(states);
        }



        /// <summary>
        /// Add a new state (SuperAdmin only)
        /// </summary>
        [Authorize]
        [HttpPost("states")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddState([FromQuery] string stateName, [FromQuery] short countryId, CancellationToken ct)
        {
            AppLogger.Info($"Adding new State: {stateName} for CountryId={countryId}");

            if (string.IsNullOrWhiteSpace(stateName))
                return BadRequest("StateName should not be null or empty.");

            if (countryId <= 0)
                return BadRequest("Invalid CountryId.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            await _masterService.AddStateAsync(stateName, userId, countryId, ct);
            return StatusCode(StatusCodes.Status201Created, $"State '{stateName}' added successfully.");
        }

        /// <summary>
        /// Update state by Id (SuperAdmin only)
        /// </summary>
        [Authorize]
        [HttpPut("states")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateState([FromQuery] short id, [FromQuery] string stateName, [FromQuery] short countryId, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Invalid State Id.");

            if (string.IsNullOrWhiteSpace(stateName))
                return BadRequest("StateName should not be null or empty.");

            if (countryId <= 0)
                return BadRequest("Invalid CountryId.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _masterService.UpdateStateAsync(id, stateName, countryId, userId, ct);
            if (!result)
                return NotFound($"State with Id={id} not found.");

            return Ok($"State '{stateName}' updated successfully.");
        }

        /// <summary>
        /// Delete state by Id (SuperAdmin only, soft delete)
        /// </summary>
        [Authorize]
        [HttpDelete("states")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteState([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var deleted = await _masterService.DeleteStateAsync(id, userId, ct);
            if (!deleted) return NotFound($"State with Id={id} not found.");

            return NoContent();
        }
        /// <summary>
        /// Get all cities with optional filters and pagination
        /// </summary>
        [HttpGet("cities")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<CityDto>>> GetCities(
        [FromQuery] short? stateId,
        [FromQuery] short? countryId,
        [FromQuery] string? name, 
        [FromQuery] int? pageNo,
        [FromQuery] int? pageSize,
         [FromQuery] string? sortOrder ,
        CancellationToken ct)
        {
            AppLogger.Info($"Fetching Cities. StateId={stateId}, CountryId={countryId}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var cities = await _masterService.GetCitiesAsync(stateId, countryId, name, sortOrder, pageNo, pageSize, ct);

            if (!cities.Items.Any())
            {
                AppLogger.Warn("No cities found for the given criteria.");
                return Ok(cities);
            }

            AppLogger.Debug($"Fetched {cities.Items.Count()} city record(s). TotalCount={cities.TotalCount}");
            return Ok(cities);
        }
        /// <summary>
        /// Add a new city (SuperAdmin only)
        /// </summary>
        [Authorize]
        [HttpPost("cities")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddCity([FromQuery] string cityName, [FromQuery] short stateId, CancellationToken ct)
        {
            AppLogger.Info($"Adding new City: {cityName}, StateId={stateId}");

            if (string.IsNullOrWhiteSpace(cityName))
                return BadRequest("CityName should not be null or empty.");

            if (stateId <= 0)
                return BadRequest("Invalid StateId.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            await _masterService.AddCityAsync(cityName, stateId, userId, ct);
            return StatusCode(StatusCodes.Status201Created, $"City '{cityName}' added successfully.");
        }

        /// <summary>
        /// Update city by Id (SuperAdmin only)
        /// </summary>
        [Authorize]
        [HttpPut("cities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateCity([FromQuery] short id, [FromQuery] string cityName, [FromQuery] short stateId, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Invalid City Id.");

            if (string.IsNullOrWhiteSpace(cityName))
                return BadRequest("CityName should not be null or empty.");

            if (stateId <= 0)
                return BadRequest("Invalid StateId.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _masterService.UpdateCityAsync(id, cityName, stateId, userId, ct);
            if (!result) return NotFound($"City with Id={id} not found.");

            return Ok($"City '{cityName}' updated successfully.");
        }


        /// <summary>
        /// Delete city by Id (SuperAdmin only, soft delete)
        /// </summary>
        [Authorize]
        [HttpDelete("cities")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteCity([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var deleted = await _masterService.DeleteCityAsync(id, userId, ct);
            if (!deleted) return NotFound($"City with Id={id} not found.");

            return NoContent();
        }

        /// <summary>
        /// Get departments by CompanyId, filterable by Id or Name
        /// </summary>
        [Authorize]
        [HttpGet("departments")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<DepartmentDto>>> GetDepartments(
        [FromQuery] short? id,
        [FromQuery] string? name,
        [FromQuery] string? sortOrder,
        [FromQuery] int? pageNo,
        [FromQuery] int? pageSize,
        [FromQuery] Guid? companyId, 
        CancellationToken ct)
        {
            AppLogger.Info($"Fetching Departments. Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}, CompanyId={companyId}");

            // Extract role from token
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);
            Guid resolvedCompanyId;

            if (isSuperAdmin)
            {
                
                if (!companyId.HasValue || companyId == Guid.Empty)
                {
                    AppLogger.Warn("SuperAdmin request missing companyId.");
                    return BadRequest("SuperAdmin must provide a valid companyId to fetch departments.");
                }

                resolvedCompanyId = companyId.Value;
                AppLogger.Info($"Using companyId from query (SuperAdmin): {resolvedCompanyId}");
            }
            else
            {
                
                //if (companyId.HasValue && companyId.Value != Guid.Empty)
                //{
                //    AppLogger.Warn($"Non-SuperAdmin user tried to fetch departments with companyId: {companyId}");
                //    return Forbid("You are not allowed to specify companyId.");
                //}

                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID in token.");
                }

                AppLogger.Info($"Using companyId from token: {resolvedCompanyId}");
            }

            sortOrder = string.IsNullOrWhiteSpace(sortOrder) ? "asc" : sortOrder.ToLower();

            var departments = await _masterService.GetDepartmentsAsync(resolvedCompanyId, id, name, sortOrder, pageNo, pageSize, ct);

            if (!departments.Items.Any())
                AppLogger.Warn("No departments found for the given criteria.");
            else
                AppLogger.Debug($"Fetched {departments.Items.Count()} department record(s). TotalCount={departments.TotalCount}");

            return Ok(departments);
        }


        /// <summary>
        /// Add a new Department (SuperAdmin only)
        /// </summary>
        /// <summary>
        /// Add a new Department (SuperAdmin only for specifying companyId)
        /// </summary>
        [Authorize]
        [HttpPost("departments")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddDepartment(
        [FromQuery] string departmentName,
        [FromQuery] Guid? companyId, // optional, but required for SuperAdmin
        CancellationToken ct)
        {
            AppLogger.Info($"Adding new Department: {departmentName}");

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

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            // Extract role from token
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;

            
            if (isSuperAdmin)
            {
                if (!companyId.HasValue || companyId.Value == Guid.Empty)
                {
                    AppLogger.Warn("SuperAdmin must specify a valid companyId in the query.");
                    return BadRequest("SuperAdmin must specify a valid companyId in the query.");
                }

                resolvedCompanyId = companyId.Value;
                AppLogger.Info($"SuperAdmin using provided companyId: {resolvedCompanyId}");
            }
            else
            {
               
                if (companyId.HasValue)
                {
                    AppLogger.Warn($"Non-SuperAdmin user tried to pass companyId in query: {companyId}");
                    return Forbid("You are not allowed to specify companyId.");
                }

                
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID in token.");
                }

                AppLogger.Info($"Using companyId from token: {resolvedCompanyId}");
            }

            
            await _masterService.AddDepartmentAsync(resolvedCompanyId, departmentName.Trim(), userId, ct);

            AppLogger.Info($"Department '{departmentName}' added successfully by UserId={userId} for CompanyId={resolvedCompanyId}.");
            return StatusCode(StatusCodes.Status201Created);
        }



        /// <summary>
        /// Update an existing Department
        /// </summary>
        [Authorize]
        [HttpPut("departments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDepartment([FromQuery] short id, [FromQuery] string departmentName, CancellationToken ct)
        {
            AppLogger.Info($"Attempting to update Department Id={id} to '{departmentName}'");

            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (string.IsNullOrWhiteSpace(departmentName))
                return BadRequest("DepartmentName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            // ✅ Extract role to detect SuperAdmin
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid? companyId = null;

            if (!isSuperAdmin)
            {
                // ✅ Permission check only for non-SuperAdmin
                if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                    throw new SecurityException("You do not have permission to update departments.");

                // ✅ Extract companyId from token
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid parsedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");

                companyId = parsedCompanyId;
                AppLogger.Info($"Non-SuperAdmin updating department for CompanyId={companyId}");
            }
            else
            {
                AppLogger.Info($"SuperAdmin detected (UserId={userId}) — skipping company-based restrictions.");
            }

           
            var result = await _masterService.UpdateDepartmentAsync(companyId, id, departmentName, userId, ct);

            if (!result)
            {
                AppLogger.Warn($"Department Id={id} not found or update failed.");
                return NotFound($"Department with Id {id} not found.");
            }

            AppLogger.Info($"Department Id={id} updated successfully by UserId={userId} (SuperAdmin={isSuperAdmin}).");
            return Ok("Department updated successfully.");
        }

        /// <summary>
        /// Soft delete a Department
        /// </summary>
        [Authorize]
        [HttpDelete("departments")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteDepartment([FromQuery] short id, CancellationToken ct)
        {
            AppLogger.Info($"Attempting to delete Department Id={id}");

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

           
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid? companyId = null;

            if (!isSuperAdmin)
            {
                // Check permission
                if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                    throw new SecurityException("You do not have permission to delete departments.");

                // Extract companyId from token
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid parsedCompanyId))
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID in token.");
                }

                companyId = parsedCompanyId;
                AppLogger.Info($"Non-SuperAdmin deleting department for CompanyId={companyId}");
            }
            else
            {
                AppLogger.Info($"SuperAdmin detected (UserId={userId}) — skipping company-based restrictions.");
            }

          
            var deleted = await _masterService.DeleteDepartmentAsync(companyId, id, userId, ct);

            if (!deleted)
            {
                AppLogger.Warn($"Department Id={id} not found or could not be deleted.");
                return NotFound($"Department with ID {id} not found.");
            }

            AppLogger.Info($"Department Id={id} deleted successfully by UserId={userId} (SuperAdmin={isSuperAdmin}).");
            return NoContent();
        }



        /// <summary>
        /// Get designations by CompanyId, filterable by Id or Name
        /// </summary>
        [Authorize]
        [HttpGet("designations")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<DesignationDto>>> GetDesignations(
    [FromQuery] short? id,
    [FromQuery] string? name,
    [FromQuery] int? pageNo,
    [FromQuery] int? pageSize,
    [FromQuery] string? sortOrder,
    [FromQuery] Guid? companyId,
    CancellationToken ct)
        {
            AppLogger.Info($"Fetching Designations. Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}, CompanyId={companyId}");

            // Extract role from token
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;

            if (isSuperAdmin)
            {
                
                if (!companyId.HasValue || companyId == Guid.Empty)
                {
                    AppLogger.Warn("SuperAdmin request missing companyId.");
                    return BadRequest("SuperAdmin must provide a valid companyId.");
                }

                resolvedCompanyId = companyId.Value;
                AppLogger.Info($"Using companyId from query (SuperAdmin): {resolvedCompanyId}");
            }
            else
            {
                // Non-SuperAdmin users cannot specify companyId
                //if (companyId.HasValue && companyId.Value != Guid.Empty)
                //{
                //    AppLogger.Warn($"Non-SuperAdmin user tried to fetch designations with companyId: {companyId}");
                //    return Forbid("You are not allowed to specify companyId.");
                //}

                // Use companyId from token
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID in token.");
                }

                AppLogger.Info($"Using companyId from token: {resolvedCompanyId}");
            }

            sortOrder = string.IsNullOrWhiteSpace(sortOrder) ? "asc" : sortOrder.ToLower();

            var designations = await _masterService.GetDesignationsAsync(resolvedCompanyId, id, name, sortOrder, pageNo, pageSize, ct);

            if (!designations.Items.Any())
                AppLogger.Warn("No designations found for the given criteria.");
            else
                AppLogger.Debug($"Fetched {designations.Items.Count()} designation record(s). TotalCount={designations.TotalCount}");

            return Ok(designations);
        }




        /// <summary>
        /// Add a new Designation (SuperAdmin only)
        /// </summary>
        [Authorize]
        [HttpPost("designations")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddDesignation(
        [FromQuery] string designationName,
        [FromQuery] Guid? companyId, // mandatory for SuperAdmin
        CancellationToken ct)
        {
            AppLogger.Info($"Adding new Designation: {designationName}");

            if (string.IsNullOrEmpty(designationName))
                return BadRequest("DesignationName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            // Extract role from token
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;

            if (isSuperAdmin)
            {
              
                if (!companyId.HasValue || companyId == Guid.Empty)
                {
                    AppLogger.Warn("SuperAdmin request missing companyId.");
                    return BadRequest("SuperAdmin must provide a valid companyId.");
                }

                resolvedCompanyId = companyId.Value;
                AppLogger.Info($"Using companyId from query (SuperAdmin): {resolvedCompanyId}");
            }
            else
            {
                // Non-SuperAdmin users cannot specify companyId
                if (companyId.HasValue && companyId.Value != Guid.Empty)
                {
                    AppLogger.Warn($"Non-SuperAdmin user tried to pass companyId in query: {companyId}");
                    return Forbid("You are not allowed to specify companyId.");
                }

                // Use companyId from token
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID in token.");
                }

                AppLogger.Info($"Using companyId from token: {resolvedCompanyId}");
            }

            await _masterService.AddDesignationAsync(resolvedCompanyId, designationName, userId, ct);

            AppLogger.Info($"Designation '{designationName}' added successfully by UserId={userId} for CompanyId={resolvedCompanyId}.");
            return StatusCode(StatusCodes.Status201Created);
        }
        /// <summary>
        /// Update an existing Designation
        /// </summary>
        [Authorize]
        [HttpPut("designations")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDesignation([FromQuery] short id, [FromQuery] string designationName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(designationName))
                return BadRequest("DesignationName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            // Determine if user is SuperAdmin
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            bool isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid? companyId = null;
            if (!isSuperAdmin)
            {
                if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                    throw new SecurityException("You do not have permission.");

                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid parsedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");

                companyId = parsedCompanyId;
            }

            var result = await _masterService.UpdateDesignationAsync(id, designationName, userId, companyId, isSuperAdmin, ct);

            if (!result)
                return NotFound();

            AppLogger.Info($"Designation Id={id} updated successfully by UserId={userId} (SuperAdmin={isSuperAdmin}).");
            return Ok("Designation updated successfully.");
        }


        /// <summary>
        /// Soft delete a Designation
        /// </summary>
        [HttpDelete("designations")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteDesignation([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            // Determine if user is SuperAdmin
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            bool isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid? companyId = null;

            if (!isSuperAdmin)
            {
                if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                    throw new SecurityException("You do not have permission.");

                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid parsedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");

                companyId = parsedCompanyId;
            }

            var deleted = await _masterService.DeleteDesignationAsync(id, userId, companyId, isSuperAdmin, ct);

            if (!deleted)
                return NotFound();

            AppLogger.Info($"Designation Id={id} deleted successfully by UserId={userId} (SuperAdmin={isSuperAdmin}).");
            return NoContent();
        }


        /// <summary>
        /// Get languages, filterable by Id or Name
        /// </summary>
        [Authorize]
        [HttpGet("languages")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<LanguageDto>>> GetLanguages(
     [FromQuery] short? id,
     [FromQuery] string? name,
     [FromQuery] string? sortOrder = "asc",
     [FromQuery] int? pageNo = null,
     [FromQuery] int? pageSize = null,
     CancellationToken ct = default)
        {
            AppLogger.Info($"Fetching Languages. Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var languages = await _masterService.GetLanguagesAsync(id, name, sortOrder, pageNo, pageSize, ct);

            if (!languages.Items.Any())
                AppLogger.Warn("No languages found for the given criteria.");
            else
                AppLogger.Debug($"Fetched {languages.Items.Count()} language record(s). TotalCount={languages.TotalCount}");

            return Ok(languages);
        }

        /// <summary>
        /// Add a new Language (SuperAdmin only)
        /// </summary>
        [HttpPost("languages")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddLanguage([FromQuery] string languageName, CancellationToken ct)
        {
            AppLogger.Info($"Adding new Language: {languageName}");

            if (string.IsNullOrEmpty(languageName))
                return BadRequest("LanguageName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            await _masterService.AddLanguageAsync(languageName, userId, ct);
            AppLogger.Info($"Language '{languageName}' added successfully by UserId={userId}.");

            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Update an existing Language
        /// </summary>
        [HttpPut("languages")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateLanguage([FromQuery] short id, [FromQuery] string languageName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(languageName))
                return BadRequest("LanguageName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var result = await _masterService.UpdateLanguageAsync(id, languageName, userId, ct);
            if (!result)
                return NotFound();

            AppLogger.Info($"Language Id={id} updated successfully by UserId={userId}.");
            return Ok("Language updated successfully.");
        }

        /// <summary>
        /// Soft delete a Language
        /// </summary>
        [HttpDelete("languages")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteLanguage([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var deleted = await _masterService.DeleteLanguageAsync(id, userId, ct);
            if (!deleted)
                return NotFound();

            AppLogger.Info($"Language Id={id} deleted successfully by UserId={userId}.");
            return NoContent();
        }

        /// <summary>
        /// Get teams by CompanyId, filterable by Id or Name
        /// </summary>
        [Authorize]
        [HttpGet("teams")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<TeamDto>>> GetTeams(
         [FromQuery] short? id,
         [FromQuery] string? name,
         [FromQuery] short? departmentId,   
         [FromQuery] string? sortOrder,      // pass "asc" or "desc"
         [FromQuery] int? pageNo,
         [FromQuery] int? pageSize,
         [FromQuery] Guid? companyId,        // optional query param for non-SuperAdmin only
         CancellationToken ct)
        {
            AppLogger.Info($"Fetching Teams. Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}, CompanyId={companyId}");

            // Extract role from token
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;

            if (isSuperAdmin)
            {
               
                if (!companyId.HasValue || companyId == Guid.Empty)
                {
                    AppLogger.Warn("SuperAdmin request missing companyId.");
                    return BadRequest("SuperAdmin must provide a valid companyId.");
                }

                resolvedCompanyId = companyId.Value;
                AppLogger.Info($"Using companyId from query (SuperAdmin): {resolvedCompanyId}");
            }
            else
            {
                //// Non-SuperAdmin users cannot specify companyId
                //if (companyId.HasValue && companyId.Value != Guid.Empty)
                //{
                //    AppLogger.Warn($"Non-SuperAdmin user tried to fetch teams with companyId: {companyId}");
                //    return Forbid("You are not allowed to specify companyId.");
                //}

                // Take companyId from token
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID in token.");
                }

                AppLogger.Info($"Using companyId from token: {resolvedCompanyId}");
            }

            // Default to ascending if sortOrder is null or invalid
            sortOrder = string.IsNullOrWhiteSpace(sortOrder) ? "asc" : sortOrder.ToLower();

            var teams = await _masterService.GetTeamsAsync(resolvedCompanyId, id, name, departmentId, sortOrder, pageNo, pageSize, ct);

            if (!teams.Items.Any())
                AppLogger.Warn("No teams found for the given criteria.");
            else
                AppLogger.Debug($"Fetched {teams.Items.Count()} team(s). TotalCount={teams.TotalCount}");

            return Ok(teams);
        }



        /// <summary>
        /// Add a new Team (SuperAdmin only)
        /// </summary>
        [HttpPost("teams")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddTeam(
         [FromQuery] string teamName,
         [FromQuery] Guid? companyId, // optional input for non-SuperAdmin
         [FromQuery] short departmentId,
         CancellationToken ct)
        {
            AppLogger.Info($"Adding new Team: {teamName}");

            if (string.IsNullOrEmpty(teamName))
                return BadRequest("TeamName should not be null or empty.");

            if (departmentId <= 0)
            {
                AppLogger.Warn("Invalid DepartmentId passed.");
                return BadRequest("DepartmentId must be a valid integer.");
            }

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            // Extract role from token
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;

            if (isSuperAdmin)
            {
               
                if (!companyId.HasValue || companyId == Guid.Empty)
                {
                    AppLogger.Warn("SuperAdmin request missing companyId.");
                    return BadRequest("SuperAdmin must provide a valid companyId.");
                }

                resolvedCompanyId = companyId.Value;
                AppLogger.Info($"Using companyId from query (SuperAdmin): {resolvedCompanyId}");
            }
            else
            {
                // Non-SuperAdmin users cannot specify companyId
                if (companyId.HasValue && companyId.Value != Guid.Empty)
                {
                    AppLogger.Warn($"Non-SuperAdmin user tried to pass companyId: {companyId}");
                    return Forbid("You are not allowed to specify companyId.");
                }

                // Take companyId from token
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out resolvedCompanyId))
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID in token.");
                }

                AppLogger.Info($"Using companyId from token: {resolvedCompanyId}");
            }

            await _masterService.AddTeamAsync(resolvedCompanyId, teamName, departmentId,  userId, ct);

            AppLogger.Info($"Team '{teamName}' added successfully by UserId={userId} for CompanyId={resolvedCompanyId}.");
            return StatusCode(StatusCodes.Status201Created);
        }



        /// <summary>
        /// Update an existing Team
        /// </summary>
        [HttpPut("teams")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateTeam([FromQuery] short id, [FromQuery] string teamName, [FromQuery] short departmentId, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                return BadRequest("TeamName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (departmentId <= 0)
                return BadRequest("DepartmentId must be greater than zero.");

            // Check SuperAdmin role
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            bool isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid? companyId = null;

            if (!isSuperAdmin)
            {
                if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                    throw new SecurityException("You do not have permission.");

                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid parsedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");

                companyId = parsedCompanyId;
            }

            var result = await _masterService.UpdateTeamAsync(id, teamName, departmentId, userId, companyId, isSuperAdmin, ct);

            if (!result)
                return NotFound();

            AppLogger.Info($"Team Id={id} updated successfully by UserId={userId} (SuperAdmin={isSuperAdmin}).");
            return Ok("Team updated successfully.");
        }

        /// <summary>
        /// Soft delete a Team
        /// </summary>
        [HttpDelete("teams")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteTeam([FromQuery] short id, [FromQuery] short departmentId, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (departmentId <= 0)
                return BadRequest("DepartmentId must be greater than zero.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            // Check SuperAdmin role
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            bool isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid? companyId = null;

            if (!isSuperAdmin)
            {
                if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                    throw new SecurityException("You do not have permission.");

                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out Guid parsedCompanyId))
                    return Unauthorized("Invalid or missing Company ID in token.");

                companyId = parsedCompanyId;
            }

            var deleted = await _masterService.DeleteTeamAsync(id, departmentId, userId, companyId, isSuperAdmin, ct);

            if (!deleted)
                return NotFound();

            AppLogger.Info($"Team Id={id} deleted successfully by UserId={userId} (SuperAdmin={isSuperAdmin}).");
            return NoContent();
        }
        /// <summary>
        /// Get shift Master Details
        /// </summary>
        [Authorize]
        [HttpGet("Shifts")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetShiftList(
          CancellationToken ct,
          [FromQuery] int? shiftId = null,
          [FromQuery] string? Name = null,
          [FromQuery] bool? isActive = null,
          [FromQuery] string? sortOrder = null, // asc/desc, nullable
          [FromQuery] int? pageNo = null,
          [FromQuery] int? pageSize = null,
          [FromQuery] Guid? companyId = null) // mandatory for SuperAdmin
        {
            if (shiftId.HasValue && shiftId <= 0)
                return BadRequest("shiftId must be greater than zero.");

            if (!int.TryParse(_user.UserId, out int loggedInUserId))
                return Unauthorized("Invalid or missing User ID in token.");

            // Extract role from token
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;

            if (isSuperAdmin)
            {
               
                if (!companyId.HasValue || companyId == Guid.Empty)
                {
                    AppLogger.Warn("SuperAdmin request missing companyId.");
                    return BadRequest("SuperAdmin must provide a valid companyId.");
                }

                resolvedCompanyId = companyId.Value;
                AppLogger.Info($"Using companyId from query (SuperAdmin): {resolvedCompanyId}");
            }
            else
            {
                // Non-SuperAdmin cannot pass companyId
                //if (companyId.HasValue && companyId != Guid.Empty)
                //{
                //    AppLogger.Warn($"Non-SuperAdmin user tried to pass companyId in query: {companyId}");
                //    return Forbid("You are not allowed to specify companyId.");
                //}

                // Take companyId from token/user context
                resolvedCompanyId = _user.CompanyId();
                if (resolvedCompanyId == Guid.Empty)
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID in token.");
                }

                AppLogger.Info($"Using companyId from token: {resolvedCompanyId}");
            }

            sortOrder = string.IsNullOrWhiteSpace(sortOrder) ? "asc" : sortOrder.ToLower();

            PagedResult<ShiftDto> result;

            if (_user.Roles.Contains("Basic User"))
                result = await _masterService.GetShiftsAsync(resolvedCompanyId, null, Name, true, sortOrder, pageNo, pageSize, ct);
            else
                result = await _masterService.GetShiftsAsync(resolvedCompanyId, shiftId, Name, isActive, sortOrder, pageNo, pageSize, ct);

            if (!result.Items.Any())
                AppLogger.Warn("No shifts found for the given criteria.");
            else
                AppLogger.Info($"Fetched {result.Items.Count()} shift(s). TotalCount={result.TotalCount}");

            return Ok(result);
        }




        /// <summary>
        /// Create a new shift
        /// </summary>
        [HttpPost("Shifts")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        public async Task<IActionResult> CreateShiftAsync(
     [FromBody] ShiftInDto dto,
     [FromQuery] Guid? companyId, // mandatory for SuperAdmin
     CancellationToken ct)
        {
            if (dto == null)
                return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            // Extract role from token
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;
            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid resolvedCompanyId;

            if (isSuperAdmin)
            {
               
                if (!companyId.HasValue || companyId == Guid.Empty)
                {
                    AppLogger.Warn("SuperAdmin request missing companyId.");
                    return BadRequest("SuperAdmin must provide a valid companyId.");
                }

                resolvedCompanyId = companyId.Value;
                AppLogger.Info($"Using companyId from query (SuperAdmin): {resolvedCompanyId}");
            }
            else
            {
                
               

                // Take companyId from token/user context
                resolvedCompanyId = _user.CompanyId();
                if (resolvedCompanyId == Guid.Empty)
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID in token.");
                }

                AppLogger.Info($"Using companyId from token: {resolvedCompanyId}");
            }

            AppLogger.Info($"Creating shift for UserId={userIdFromToken}, CompanyId={resolvedCompanyId}: {dto.ShiftName}");

            // Call service with userId and companyId
            var createdShift = await _masterService.CreateShiftAsync(dto, userIdFromToken, resolvedCompanyId, ct);

            AppLogger.Info($"Shift created successfully. Id={createdShift.ShiftId}, Name={createdShift.ShiftName}");

            return CreatedAtAction(
                nameof(GetShiftList), // or any GET method to fetch shifts
                new { shiftId = createdShift.ShiftId },
                createdShift
            );
        }




        /// <summary>
        /// Update an existing shift
        /// </summary>
        [HttpPut("Shifts")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateShiftAsync([FromBody] ShiftUpdateDto dto, CancellationToken ct)
        {
            if (dto == null)
                return BadRequest("Invalid input.");

            if (!int.TryParse(_user.UserId, out int userIdFromToken))
                return Unauthorized("Invalid or missing User ID in token.");

            AppLogger.Info($"Updating shift Id={dto.ShiftId} by UserId={userIdFromToken}");

            var result = await _masterService.UpdateShiftAsync(dto, userIdFromToken, ct);
            return result
                ? Ok("Shift record updated successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Update failed.");
        }

        /// <summary>
        /// Delete a shift by Id (soft delete)
        /// </summary>
        [HttpDelete("Shifts/{id}")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteShift(short id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Invalid Shift Id.");

            // Extract user ID from token
            if (!int.TryParse(_user.UserId, out int deletedBy))
                return Unauthorized("Invalid or missing User ID in token.");

            AppLogger.Info($"[Controller] Request to delete ShiftId={id} by UserId={deletedBy}");

           

            var result = await _masterService.DeleteShiftAsync(id, deletedBy, ct);

            return result
                ? Ok("Shift record deleted successfully.")
                : StatusCode(StatusCodes.Status500InternalServerError, "Delete failed.");
        }



        /// <summary>
        /// Get all achievement types, optionally filterable by Id or Name, with paging support
        /// </summary>
        [Authorize]
        [HttpGet("achievement-types")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<AchievementTypeDto>>> GetAchievementTypes(
     [FromQuery] int? id,
     [FromQuery] string? name,
     [FromQuery] int? pageNo,
     [FromQuery] int? pageSize,
     [FromQuery] string? sortOrder , 
     CancellationToken ct = default)
        {
            AppLogger.Info($"Fetching AchievementTypes. Id={id}, TypeName={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var result = await _masterService.GetAchievementTypesAsync(id, name, pageNo, pageSize, sortOrder, ct);

            if (!result.Items.Any())
                AppLogger.Warn("No AchievementTypes found for the given criteria.");

            return Ok(result);
        }


        /// <summary>
        /// Add a new achievement type
        /// </summary>
        [Authorize]
        [HttpPost("achievement-types")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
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

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            AppLogger.Info($"Adding achievement type '{typeName}' by UserId={userId}");
            await _masterService.AddAchievementTypeAsync(typeName, userId, ct);
            AppLogger.Info($"Achievement type '{typeName}' added successfully by UserId={userId}");

            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Update an existing achievement type
        /// </summary>
        [Authorize]
        [HttpPut("achievement-types")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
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

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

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

        /// <summary>
        /// Delete an achievement type by Id (soft delete)
        /// </summary>
        [Authorize]
        [HttpDelete("achievement-types")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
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

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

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

        /// <summary>
        /// Get menus optionally by Id
        /// </summary>
        [Authorize]
        [HttpGet("menus")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<GetMenuDto>>> GetMenus([FromQuery] int? id, CancellationToken ct)
        {
            AppLogger.Info($"Fetching menus. Id={id}");
            var menus = await _masterService.GetMenusAsync(id, ct);
            AppLogger.Info($"Fetched {menus.Count()} menus.");
            return Ok(menus);
        }

        /// <summary>
        /// Add a new menu
        /// </summary>
        [Authorize]
        [HttpPost("menus")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMenu([FromBody] MenuDto menuDto, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
                return BadRequest("MenuName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            AppLogger.Info($"Adding menu '{menuDto.MenuName}' by UserId={userId}");
            await _masterService.AddMenuAsync(menuDto, userId, ct);
            AppLogger.Info($"Menu '{menuDto.MenuName}' added successfully by UserId={userId}");
            return StatusCode(StatusCodes.Status201Created);
        }

        ///// <summary>
        ///// Get all menus including inactive ones
        ///// </summary>
        //[Authorize]
        //[HttpGet("allmenus")]
        //[EnableRateLimiting(PolicyNames.SlidingPerIp)]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> GetAllMenus([FromQuery] int? menuId, CancellationToken ct)
        //{
        //    AppLogger.Info($"Fetching menus. MenuId={menuId?.ToString() ?? "null"}");

        //    var menus = await _masterService.GetMenusAsyncs(menuId, ct);

        //    if (menus == null || !menus.Any())
        //    {
        //        AppLogger.Warn("No menus found.");
        //        return NotFound("No menus found.");
        //    }

        //    return Ok(menus);
        //}

        /// <summary>
        /// Update a menu by Id
        /// </summary>
        [Authorize]
        [HttpPut("menus/{id}")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateMenu(int id, [FromBody] MenuDto menuDto, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
                return BadRequest("MenuName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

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

        /// <summary>
        /// Delete a menu by Id
        /// </summary>
        [Authorize]
        [HttpDelete("menus")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMenu([FromQuery] int id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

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


        [Authorize]
        [HttpGet("MenuTransactions")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<MenuTransactionResponseDto>>> GetMenuTransactions(
     [FromQuery] long? id,
     [FromQuery] short? roleId,
     CancellationToken ct)
        {
            // Try all possible claim names for role
            var roleClaim = User.FindFirst("rolename")?.Value
                            ?? User.FindFirst(ClaimTypes.Role)?.Value
                            ?? User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            bool isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            Guid? companyId = null;

            // For non–Super Admin users, get companyId from token
            if (!isSuperAdmin)
            {
                var companyIdClaim = User.FindFirst("companyid")?.Value;
                if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out var tokenCompanyId))
                {
                    AppLogger.Warn("Invalid or missing Company ID in token.");
                    return Unauthorized("Invalid or missing Company ID.");
                }
                companyId = tokenCompanyId;
            }

            AppLogger.Info($"Fetching MenuTransactions. Id={id}, RoleId={roleId}, Role={roleClaim}, CompanyId={companyId}");

            var menuTransactions = await _masterService.GetMenuTransactionsAsync(id, roleId, roleClaim, companyId, ct);

            AppLogger.Info($"Fetched {menuTransactions.Count()} menu transactions for Role={roleClaim}");
            return Ok(menuTransactions);
        }
        /// <summary>
        /// Get menu transactions optionally by Id or RoleId
        /// </summary>
        [HttpGet("role-menus")]
        public async Task<IActionResult> GetRoleMenus(
        [FromQuery] Guid companyId,
        [FromQuery] int? menuId,
        CancellationToken ct)
        {
            var data = await _masterService.GetRoleMenusAsync(companyId, menuId, ct);
            return Ok(data);
        }

        /// <summary>
        /// Add a new menu transaction
        /// </summary>
        [Authorize]
        [HttpPost("MenuTransactions")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMenuTransaction(
     [FromBody] MenuTransactionRequestDto request,
     CancellationToken ct)
        {
            if (request == null || request.MenuTransactions == null || !request.MenuTransactions.Any())
                return BadRequest("Invalid menu transaction data.");

            if (request.CompanyId == Guid.Empty)
                return BadRequest("CompanyId must be provided in body.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            AppLogger.Info($"Adding menu transactions for CompanyId={request.CompanyId} by UserId={userId}. PayloadCount={request.MenuTransactions.Count}");

            await _masterService.AddMenuTransactionAsync(request.MenuTransactions, userId, request.CompanyId, ct);

            AppLogger.Info($"Menu transactions added successfully for CompanyId={request.CompanyId} by UserId={userId}");

            return StatusCode(StatusCodes.Status201Created);
        }


        /// <summary>
        /// Update an existing menu transaction
        /// </summary>
        [Authorize]
        [HttpPut("MenuTransactions")]
        public async Task<IActionResult> UpdateMenuTransaction(
         [FromQuery] Guid companyId,             
         [FromBody] List<MenuTransactionInDto> dtos,
         CancellationToken ct)
            {
            if (dtos == null || !dtos.Any())
                return BadRequest("Invalid request.");

            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid User ID.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("Permission denied.");

            AppLogger.Info($"Updating menu transactions for CompanyId={companyId} by UserId={userId}");

            var result = await _masterService.UpdateMenuTransactionAsync(
                dtos,
                userId,
                companyId,           
                ct
            );

            return Ok(result);
        }


        ///// <summary>
        ///// Delete a menu transaction by RoleId
        ///// </summary>
        //[Authorize]
        //[HttpDelete("MenuTransactions")]
        //[EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        //[ProducesResponseType(StatusCodes.Status204NoContent)]
        //[ProducesResponseType(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(StatusCodes.Status403Forbidden)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public async Task<IActionResult> DeleteMenuTransaction([FromQuery] short roleId, CancellationToken ct)
        //{
        //    if (roleId <= 0)
        //        return BadRequest("RoleId must be greater than 0.");

        //    // Extract user info
        //    if (!int.TryParse(_user.UserId, out int userId))
        //        return Unauthorized("Invalid or missing User ID in token.");

        //    // Extract role info
        //    var roleClaim = User.FindFirst("role")?.Value ??
        //                    User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

        //    var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

        //    // Extract companyId (only if not SuperAdmin)
        //    Guid companyId = Guid.Empty;
        //    if (!isSuperAdmin)
        //    {
        //        var companyIdClaim = User.FindFirst("companyid")?.Value;
        //        if (string.IsNullOrEmpty(companyIdClaim) || !Guid.TryParse(companyIdClaim, out companyId))
        //            return Unauthorized("Invalid or missing Company ID in token.");
        //    }

        //    // Permission check
        //    if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
        //        throw new SecurityException("You do not have permission.");

        //    AppLogger.Info($"[Controller] Deleting MenuTransactions → RoleId={roleId}, CompanyId={companyId}, UserId={userId}, IsSuperAdmin={isSuperAdmin}");

        //    // ✅ Pass Guid.Empty for Super Admin — repo will skip filtering
        //    var deleted = await _masterService.DeleteMenuTransactionsByRoleAsync(roleId, userId, companyId, ct);

        //    if (!deleted)
        //    {
        //        AppLogger.Warn($"[Controller] No active MenuTransactions found for RoleId={roleId}, CompanyId={companyId}.");
        //        return NotFound($"No active MenuTransactions found for RoleId {roleId}.");
        //    }

        //    AppLogger.Info($"[Controller] MenuTransactions deleted successfully → RoleId={roleId}, CompanyId={companyId}, UserId={userId}");
        //    return NoContent();
        //}




        /// <summary>
        /// Get MasterMeta records optionally by Id or Name
        /// </summary>
        [Authorize]
        [HttpGet("MasterMeta")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<MasterMetaDto>>> GetMasterMeta(
    [FromQuery] short? id,
    [FromQuery] string? name,
    [FromQuery] string? sortOrder , 
    [FromQuery] int? pageNo,
    [FromQuery] int? pageSize,
    CancellationToken ct)
        {
            AppLogger.Info($"Fetching MasterMeta. Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var result = await _masterService.GetMasterMetaAsync(id, name, sortOrder, pageNo, pageSize, ct);

            AppLogger.Info($"Fetched {result.Items.Count()} MasterMeta records out of {result.TotalCount}");
            return Ok(result);
        }


        /// <summary>
        /// Add a new MasterMeta record
        /// </summary>
        [Authorize]
        [HttpPost("MasterMeta")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddMasterMeta(
            [FromQuery] string masterName,
            [FromQuery] string? columnName,
            [FromQuery] string? endpointName,
            string? columnId,
            CancellationToken ct)
        {
            if (string.IsNullOrEmpty(masterName))
                return BadRequest("MasterName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            var dto = new MasterMetaInDto { MasterName = masterName, ColumnName = columnName, EndpointName = endpointName };

            AppLogger.Info($"Adding MasterMeta '{masterName}' by UserId={userId}");
            await _masterService.AddMasterMetaAsync(dto, userId, ct);
            AppLogger.Info($"MasterMeta '{masterName}' added successfully by UserId={userId}");

            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Update an existing MasterMeta record
        /// </summary>
        [Authorize]
        [HttpPut("MasterMeta")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateMasterMeta(
            [FromQuery] short id,
            [FromQuery] string masterName,
            [FromQuery] string? columnName,
            [FromQuery] string? endpointName,
            string? columnId,
            CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(masterName))
                return BadRequest("MasterName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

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

        /// <summary>
        /// Delete a MasterMeta record
        /// </summary>
        [Authorize]
        [HttpDelete("MasterMeta")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteMasterMeta([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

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


        /// <summary>
        /// Retrieves a paged list of ShiftTypes optionally filtered by id or name.
        /// </summary>
        /// <param name="id">Optional ShiftType Id to filter the results.</param>
        /// <param name="name">Optional name to search ShiftTypes.</param>
        /// <param name="pageNo">Optional page number for pagination.</param>
        ///  /// <param name="sortOrder">Sorting data.</param>
        /// <param name="pageSize">Optional page size for pagination.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Paged list of ShiftTypes.</returns>
        [Authorize]
        [HttpGet("ShiftType")]
        [EnableRateLimiting(PolicyNames.SlidingPerIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PagedResult<ShiftTypeDto>>> GetShiftTypes(
     [FromQuery] int? id,
     [FromQuery] string? name,
     [FromQuery] int? pageNo,
     [FromQuery] int? pageSize,
     [FromQuery] string? sortOrder = "asc",   
     CancellationToken ct = default)
        {
            AppLogger.Info($"Fetching ShiftTypes. Id={id}, Name={name}, SortOrder={sortOrder}, PageNo={pageNo}, PageSize={pageSize}");

            var result = await _masterService.GetShiftTypesAsync(id, name, pageNo, pageSize, sortOrder, ct);

            AppLogger.Info($"Fetched {result.Items.Count()} ShiftTypes out of {result.TotalCount}");
            return Ok(result);
        }


        /// <summary>
        /// Adds a new ShiftType to the system.
        /// </summary>
        /// <param name="shiftTypeName">Name of the ShiftType to create.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Status code 201 if created successfully.</returns>
        [Authorize]
        [HttpPost("ShiftType")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddShiftType([FromQuery] string shiftTypeName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(shiftTypeName))
                return BadRequest("ShiftTypeName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

            AppLogger.Info($"Adding ShiftType '{shiftTypeName}' by UserId={userId}");
            await _masterService.AddShiftTypeAsync(shiftTypeName, userId, ct);
            AppLogger.Info($"ShiftType '{shiftTypeName}' added successfully by UserId={userId}");
            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Updates an existing ShiftType.
        /// </summary>
        /// <param name="id">Id of the ShiftType to update.</param>
        /// <param name="shiftTypeName">New name for the ShiftType.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Status code 200 if updated successfully, 404 if not found.</returns>
        [Authorize]
        [HttpPut("ShiftType")]
        [EnableRateLimiting(PolicyNames.TokenBucketPerUserOrIp)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateShiftType([FromQuery] int id, [FromQuery] string shiftTypeName, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(shiftTypeName))
                return BadRequest("ShiftTypeName should not be null or empty.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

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

        /// <summary>
        /// Deletes an existing ShiftType.
        /// </summary>
        /// <param name="id">Id of the ShiftType to delete.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Status code 204 if deleted successfully, 404 if not found.</returns>
        [Authorize]
        [HttpDelete("ShiftType")]
        [EnableRateLimiting(PolicyNames.ConcurrencyHeavy)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteShiftType([FromQuery] int id, CancellationToken ct)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (!await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
                throw new SecurityException("You do not have permission.");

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
        /// <summary>
        /// Retrieves a paginated list of Approve Checklists for the current user's company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="id">Optional. The ID of a specific approve checklist to filter by.</param>
        /// <param name="checkListId">Optional. The ID of a specific checklist to filter by.</param>
        /// <param name="name">Optional. The name of the checklist to search for.</param>
        /// <param name="pageNo">Optional. The page number for pagination. Defaults to 1 if not provided.</param>
        /// <param name="pageSize">Optional. The number of items per page for pagination. Defaults to 10 if not provided.</param>
        /// <param name="ct">A <see cref="CancellationToken"/> to observe while waiting for the task to complete.</param>
        /// <returns>
        /// Returns an <see cref="ActionResult{PagedResult}"/> containing a paged list of <see cref="ApproveCheckListDto"/> items:
        /// <list type="bullet">
        /// <item><description>Returns <see cref="UnauthorizedResult"/> 401 if the company ID in the token is invalid or missing.</description></item>
        /// <item><description>Returns <see cref="OkObjectResult"/> 200 with an empty list if no checklists match the given criteria.</description></item>
        /// <item><description>Returns <see cref="OkObjectResult"/> 200 with the paginated list of checklists if results are found.</description></item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// Authorization is required. The endpoint extracts the company ID from the user's JWT token and fetches checklists only for that company.
        /// Logs are created for auditing both fetch attempts and results.
        /// Supports optional filtering by checklist ID and name, as well as pagination.
        /// </remarks>

        [Authorize]
        [HttpGet("ApproveCheckLists")]
        public async Task<ActionResult<PagedResult<ApproveCheckListDto>>> GetApproveCheckLists(
    [FromQuery] Guid? companyId,
    [FromQuery] short? id,
    [FromQuery] int? checkListId,
    [FromQuery] string? name,
    [FromQuery] int? pageNo,
    [FromQuery] int? pageSize,
    CancellationToken ct)
        {
            AppLogger.Info($"Fetching ApproveCheckLists. Id={id}, Name={name}, PageNo={pageNo}, PageSize={pageSize}");
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
           
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            if (isSuperAdmin)
            {
                if (companyId == null || companyId == Guid.Empty)
                {
                    AppLogger.Warn("CompanyId is either null or empty for Super Admin.");
                    return BadRequest("CompanyId should not be null or empty for Super Admin.");
                }
                var result = await _masterService.GetApproveCheckListsAsync(id, checkListId, name, (Guid)companyId, pageNo, pageSize, ct);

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
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
            {
                var companyIdClaim = _user.CompanyId();
                if (companyId.HasValue && companyIdClaim != companyId)
                    throw new ForbiddenException("You can only create approve checklist data for your own company.");
                var result = await _masterService.GetApproveCheckListsAsync(id, checkListId, name, (Guid)companyIdClaim, pageNo, pageSize, ct);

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
            else
            {
                throw new SecurityException("You do not have permission.");
            }
        }
        // <summary>
        /// Adds a new Approve Checklist for the company of the current user.
        /// <param name="checkListId">The id of the checklist to be added.</param>
        /// <param name="companyId"></param>
        /// <param name="ct">A token to observe while waiting for the task to complete.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> indicating the result of the add operation:
        /// <list type="bullet">
        /// <item><description><see cref="StatusCodeResult"/> 201 (Created) if the checklist was successfully added.</description></item>
        /// <item><description><see cref="BadRequestResult"/> 400 if the checklist name is null or empty.</description></item>
        /// <item><description><see cref="UnauthorizedResult"/> 401 if the user or company information in the token is invalid or missing.</description></item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// Authorization is required. The current user's ID and company ID are extracted from the JWT token. 
        /// The operation logs the creation action and persists the checklist in the database.
        /// </remarks>
        [Authorize]
        [HttpPost("ApproveCheckLists")]
        public async Task<IActionResult> AddApproveCheckList(
            [FromQuery] int checkListId,
            [FromQuery] Guid? companyId,
            CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (checkListId<=0)
            {
                AppLogger.Warn("CheckListId is either zero or less than zero");
                return BadRequest("CheckListId should not be zero or less than zero.");
            }
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);

            if (isSuperAdmin)
            {
                if (companyId == null || companyId == Guid.Empty)
                {
                    AppLogger.Warn("CompanyId is either null or empty for Super Admin.");
                    return BadRequest("CompanyId should not be null or empty for Super Admin.");
                }
                await _masterService.AddApproveCheckListAsync(checkListId, userId, (Guid)companyId, ct);

                AppLogger.Info($"ApproveCheckList '{checkListId}' added successfully by UserId={userId}.");
                return StatusCode(StatusCodes.Status201Created);
            }
            else if(await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
            {
                var companyIdClaim = _user.CompanyId();
                if (companyId.HasValue && companyIdClaim != companyId)
                    throw new ForbiddenException("You can only create approve checklist data for your own company.");
                await _masterService.AddApproveCheckListAsync(checkListId, userId, companyIdClaim, ct);
                return StatusCode(StatusCodes.Status201Created);
            }
            else
            {
                throw new SecurityException("You do not have permission.");
            }
               
        }
        /// <summary>
        /// Updates the name of an existing Approve Checklist record.
        /// </summary>
        /// <param name="id">The unique identifier of the Approve Checklist to update.</param>
        /// <param name="checkListId"></param>
        /// <param name="companyId"></param>
        /// <param name="ct">A token to observe while waiting for the task to complete.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> indicating the result of the operation:
        /// <list type="bullet">
        /// <item><description><see cref="OkResult"/> if the checklist was successfully updated.</description></item>
        /// <item><description><see cref="BadRequestResult"/> if <paramref name="checkListId"/> is zero or less than zero.</description></item>
        /// <item><description><see cref="UnauthorizedResult"/> if the user or company information is invalid or missing in the token.</description></item>
        /// <item><description><see cref="NotFoundResult"/> if the specified checklist ID does not exist.</description></item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This endpoint requires authorization.
        /// It retrieves the current user and company information from the JWT token claims.
        /// </remarks>
        [Authorize]
        [HttpPut("ApproveCheckLists")]
        public async Task<IActionResult> UpdateApproveCheckList(
            [FromQuery] short id,
            [FromQuery] int checkListId,
           [FromQuery] Guid? companyId,
            CancellationToken ct)
        {
            var userId = _user.UserIdInt();
            if (userId <= 0)
                return Unauthorized("Invalid user information in token.");
            if (checkListId <= 0)
            {
                AppLogger.Warn("CheckListId is either zero or less than zero");
                return BadRequest("CheckListId should not be zero or less than zero.");
            }
            var roleClaim = User.FindFirst("role")?.Value ??
                            User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value;

            var isSuperAdmin = string.Equals(roleClaim, "Super Admin", StringComparison.OrdinalIgnoreCase);
            if (isSuperAdmin)
            {
                if (companyId == null || companyId == Guid.Empty)
                {
                    AppLogger.Warn("CompanyId is either null or empty for Super Admin.");
                    return BadRequest("CompanyId should not be null or empty for Super Admin.");
                }
                await _masterService.UpdateApproveCheckListAsync(id, checkListId, userId, (Guid)companyId, ct);

                AppLogger.Info($"ApproveCheckList '{checkListId}' updated successfully by UserId={userId}.");
                return Ok();
            }
            else if (await _user.HasPermissionAsync(userId, PermissionConstants.GlobalMasters.MastersManage, ct))
            {
                var companyIdClaim = _user.CompanyId();
                if (companyId.HasValue && companyIdClaim != companyId)
                    throw new ForbiddenException("You can only create approve checklist data for your own company.");
                await _masterService.UpdateApproveCheckListAsync(id, checkListId, userId, companyIdClaim, ct);

                AppLogger.Info($"ApproveCheckList '{checkListId}' updated successfully by UserId={userId}.");
                return Ok();
            }
            else
            {
                throw new SecurityException("You do not have permission.");
            }
           
        }
        /// <summary>
        /// Soft deletes an existing Approve Checklist by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the Approve Checklist to delete.</param>
        /// <param name="ct">A token to observe while waiting for the task to complete.</param>
        /// <returns>
        /// Returns an <see cref="IActionResult"/> indicating the result of the delete operation:
        /// <list type="bullet">
        /// <item><description><see cref="NoContentResult"/> if the checklist was successfully soft-deleted.</description></item>
        /// <item><description><see cref="BadRequestResult"/> if the provided <paramref name="id"/> is invalid.</description></item>
        /// <item><description><see cref="UnauthorizedResult"/> if the user information in the token is invalid or missing.</description></item>
        /// <item><description><see cref="NotFoundResult"/> if the checklist with the specified ID was not found.</description></item>
        /// </list>
        /// </returns>
        /// <remarks>
        /// This operation performs a **soft delete**, meaning the record remains in the database but is marked as inactive.
        /// Authorization is required, and the current user ID is extracted from the JWT token.
        /// </remarks>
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
        /// <summary>
        /// Retrieves a paginated list of CheckList records, optionally filtered by id or name.
        /// </summary>
        /// <param name="id">Optional CheckList Id to filter the results.</param>
        /// <param name="name">Optional name to search CheckLists.</param>
        /// <param name="sortOrder">Sorting order, "asc" or "desc".</param>
        /// <param name="pageNo">Optional page number for pagination.</param>
        /// <param name="pageSize">Optional page size for pagination.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Paged list of CheckList records.</returns>

        [HttpGet("CheckList")]
        public async Task<IActionResult> GetCheckLists(
     [FromQuery] short? id,
     [FromQuery] string? name,
     [FromQuery] string? sortOrder = "asc",
     [FromQuery] int? pageNo = 1,
     [FromQuery] int? pageSize = 11,
     CancellationToken ct = default)
        {
            // Normalize sort order
            sortOrder = (sortOrder?.ToLower() == "desc") ? "desc" : "asc";

            // Basic validation
            if (pageNo <= 0 || pageSize <= 0)
            {
                AppLogger.Warn($"Invalid pagination values. PageNo={pageNo}, PageSize={pageSize}");
                return BadRequest("Page number and page size must be positive values.");
            }

            AppLogger.Info(
                $"Fetching CheckLists. " +
                $"Id={id}, Name={name}, SortOrder={sortOrder}, " +
                $"PageNo={pageNo}, PageSize={pageSize}"
            );

            var checkLists = await _masterService.GetCheckListAsync(
                id, name, sortOrder, pageNo, pageSize, ct
            );

            if (checkLists == null)
            {
                AppLogger.Error("MasterService returned NULL for GetCheckListAsync().");
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  "Unexpected error while fetching checklists.");
            }

            if (checkLists.Items == null || !checkLists.Items.Any())
            {
                AppLogger.Warn("No checklists found for the given criteria.");
                return Ok(new PagedResult<CheckList>
                {
                    Items = Enumerable.Empty<CheckList>(),
                    PageNo = pageNo!.Value,
                    PageSize = pageSize!.Value,
                    TotalCount = 0
                });
            }

            AppLogger.Debug($"Fetched {checkLists.Items.Count()} checklist record(s). " +
                            $"TotalCount={checkLists.TotalCount}");

            return Ok(checkLists);
        }


    }
}
