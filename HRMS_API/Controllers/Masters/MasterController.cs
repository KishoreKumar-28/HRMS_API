using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMS_API.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IMasterService _masterService;

        public RoleController(IMasterService roleService)
        {
            _masterService = roleService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles([FromQuery] short? id, [FromQuery] string? name)
        {
            var roles = await _masterService.GetRolesAsync(id, name);
            return Ok(roles);
        }
        [HttpPost]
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
        [HttpPut("Update")]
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



        [HttpDelete("delete")] 
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteRole([FromQuery] short id)
        {
            if (id <= 0)
                return BadRequest("EditedBy must be greater than 0.");

            var deleted = await _masterService.DeleteRoleAsync(id);

            if (!deleted)
                return StatusCode(StatusCodes.Status404NotFound);

            return StatusCode(StatusCodes.Status204NoContent);
        }


    }
}
