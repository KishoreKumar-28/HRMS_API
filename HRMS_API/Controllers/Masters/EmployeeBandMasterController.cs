using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Masters
{
    /// <summary>
    /// API controller for managing employee band master data.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EmployeeBandMasterController : ControllerBase
    {
        private readonly IEmployeeBandService _employeeBandService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeBandMasterController"/> class.
        /// </summary>
        /// <param name="employeeBandService">Service for employee band operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public EmployeeBandMasterController(IEmployeeBandService employeeBandService, CurrentUserAccessor user)
        {
            _employeeBandService = employeeBandService;
            _user = user;
        }

        /// <summary>
        /// Retrieves all employee bands.
        /// </summary>
        /// <returns>A list of employee bands.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EmployeeBandDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var bands = await _employeeBandService.GetAllEmployeeBandsAsync();
            return Ok(bands);
        }

        /// <summary>
        /// Retrieves an employee band by its ID.
        /// </summary>
        /// <param name="id">The ID of the employee band.</param>
        /// <returns>The employee band if found; otherwise, 404.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(EmployeeBandDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var band = await _employeeBandService.GetEmployeeBandAsync(id);
            if (band == null)
                return NotFound(new { message = $"Employee band with ID {id} not found" });
            return Ok(band);
        }

        /// <summary>
        /// Creates a new employee band.
        /// </summary>
        /// <param name="bandDto">The employee band data to create.</param>
        /// <returns>The created employee band.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(EmployeeBandDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Create([FromBody] EmployeeBandDto bandDto)
        {
            if (!_user.IsSuperAdmin())
                return Forbid();
            if (bandDto == null)
                return BadRequest(new { message = "Employee band data cannot be null" });
            bandDto.CreatedBy = _user.UserIdInt();
            var created = await _employeeBandService.CreateEmployeeBandAsync(bandDto);
            return CreatedAtAction(nameof(GetById), new { id = created.BandId }, created);
        }

        /// <summary>
        /// Updates an existing employee band.
        /// </summary>
        /// <param name="id">The ID of the employee band to update.</param>
        /// <param name="bandDto">The updated employee band data.</param>
        /// <returns>The updated employee band if successful.</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(EmployeeBandDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeBandDto bandDto)
        {
            if (!_user.IsSuperAdmin())
                return Forbid();
            if (bandDto == null)
                return BadRequest(new { message = "Employee band data cannot be null" });
            if (id != bandDto.BandId)
                return BadRequest(new { message = "ID in route must match ID in request body" });
            var existing = await _employeeBandService.GetEmployeeBandAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Employee band with ID {id} not found" });
            bandDto.EditedBy = _user.UserIdInt();
            var updated = await _employeeBandService.UpdateEmployeeBandAsync(bandDto);
            return Ok(updated);
        }

        /// <summary>
        /// Deletes an employee band by its ID.
        /// </summary>
        /// <param name="id">The ID of the employee band to delete.</param>
        /// <returns>No content if deletion is successful.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_user.IsSuperAdmin())
                return Forbid();
            var existing = await _employeeBandService.GetEmployeeBandAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Employee band with ID {id} not found" });
            await _employeeBandService.DeleteEmployeeBandAsync(id, _user.UserIdInt());
            return NoContent();
        }

        /// <summary>
        /// Retrieves all employee bands for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter employee bands.</param>
        /// <returns>A list of employee bands for the specified company.</returns>
        [HttpGet("company/{companyId}")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeBandDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCompanyId(Guid companyId)
        {
            var bands = await _employeeBandService.GetByCompanyIdAsync(companyId);
            return Ok(bands);
        }
    }
}
