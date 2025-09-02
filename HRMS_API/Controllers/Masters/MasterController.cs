using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS_API.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly IMasterService _masterService;

        public MasterController(IMasterService roleService)
        {
            _masterService = roleService;
        }
        [HttpGet("Roles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles([FromQuery] short? id, [FromQuery] string? name)
        {
            var roles = await _masterService.GetRolesAsync(id, name);
            return Ok(roles);
        }

        [HttpPost("Roles")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddRole([FromQuery] string roleName)
        {
            if (string.IsNullOrEmpty(roleName))
                return BadRequest("RoleName should not be null or empty.");

          

            await _masterService.AddRoleAsync(roleName);

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("Roles")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateRole([FromQuery] short id, [FromQuery] string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return BadRequest("RoleName should not be null or empty.");

            var result = await _masterService.UpdateRoleAsync(id, roleName);

            if (!result)
                return StatusCode(StatusCodes.Status404NotFound);

            return StatusCode(StatusCodes.Status200OK);
        }

        [HttpDelete("Roles")] 
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteRole([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            var deleted = await _masterService.DeleteRoleAsync(id);

            if (!deleted)
                return StatusCode(StatusCodes.Status404NotFound);

            return StatusCode(StatusCodes.Status204NoContent);
        }

        [HttpGet("countries")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Country>>> GetCountries([FromQuery] short? id, [FromQuery] string? name)
        {
            var countries = await _masterService.GetCountriesAsync(id, name);
            return Ok(countries);
        }

        [HttpPost("countries")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddCountry([FromQuery] string countryName)
        {
            if (string.IsNullOrEmpty(countryName))
                return BadRequest("CountryName should not be null or empty.");

            await _masterService.AddCountryAsync(countryName);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("countries")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCountry([FromQuery] short id, [FromQuery] string countryName)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                return BadRequest("CountryName should not be null or empty.");

            var result = await _masterService.UpdateCountryAsync(id, countryName);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("countries")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCountry([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            var deleted = await _masterService.DeleteCountryAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
        [HttpGet("states")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<State>>> GetStates([FromQuery] short? id, [FromQuery] string? name)
        {
            var states = await _masterService.GetStatesAsync(id, name);
            return Ok(states);
        }

        [HttpPost("states")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddState([FromQuery] string stateName)
        {
            if (string.IsNullOrEmpty(stateName))
                return BadRequest("StateName should not be null or empty.");
           

            await _masterService.AddStateAsync(stateName);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("states")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateState([FromQuery] short id, [FromQuery] string stateName)
        {
            if (string.IsNullOrWhiteSpace(stateName))
                return BadRequest("StateName should not be null or empty.");
           

            var result = await _masterService.UpdateStateAsync(id, stateName);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("states")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteState([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            var deleted = await _masterService.DeleteStateAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
        [HttpGet("cities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<City>>> GetCities([FromQuery] short? id, [FromQuery] string? name)
        {
            var cities = await _masterService.GetCitiesAsync(id, name);
            return Ok(cities);
        }

        [HttpPost("cities")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddCity([FromQuery] string cityName)
        {
            if (string.IsNullOrEmpty(cityName))
                return BadRequest("CityName should not be null or empty.");

            await _masterService.AddCityAsync(cityName);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut("cities")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCity([FromQuery] short id, [FromQuery] string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                return BadRequest("CityName should not be null or empty.");

            var result = await _masterService.UpdateCityAsync(id, cityName);

            if (!result)
                return NotFound();

            return Ok();
        }

        [HttpDelete("cities")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCity([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0.");

            var deleted = await _masterService.DeleteCityAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }


    }
}
