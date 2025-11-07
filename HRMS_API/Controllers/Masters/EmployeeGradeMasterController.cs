using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Masters
{
    /// <summary>
    /// API controller for managing employee grade master data.
    /// </summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EmployeeGradeMasterController : ControllerBase
    {
        private readonly IEmployeeGradeService _employeeGradeService;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeGradeMasterController"/> class.
        /// </summary>
        /// <param name="employeeGradeService">Service for employee grade operations.</param>
        /// <param name="user">Accessor for current user information.</param>
        public EmployeeGradeMasterController(IEmployeeGradeService employeeGradeService, CurrentUserAccessor user)
        {
            _employeeGradeService = employeeGradeService;
            _user = user;
        }

        /// <summary>
        /// Retrieves all employee grades.
        /// </summary>
        /// <returns>A list of employee grades.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EmployeeGradeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var grades = await _employeeGradeService.GetAllEmployeeGradesAsync();
            return Ok(grades);
        }

        /// <summary>
        /// Retrieves an employee grade by its ID.
        /// </summary>
        /// <param name="id">The ID of the employee grade.</param>
        /// <returns>The employee grade if found; otherwise, 404.</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(EmployeeGradeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            var grade = await _employeeGradeService.GetEmployeeGradeAsync(id);
            if (grade == null)
                return NotFound(new { message = $"Employee grade with ID {id} not found" });
            return Ok(grade);
        }

        /// <summary>
        /// Creates a new employee grade.
        /// </summary>
        /// <param name="gradeDto">The employee grade data to create.</param>
        /// <returns>The created employee grade.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(EmployeeGradeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Create([FromBody] EmployeeGradeDto gradeDto)
        {
            if (!_user.IsSuperAdmin())
                return Forbid();
            if (gradeDto == null)
                return BadRequest(new { message = "Employee grade data cannot be null" });
            gradeDto.CreatedBy = _user.UserIdInt();
            var created = await _employeeGradeService.CreateEmployeeGradeAsync(gradeDto);
            return CreatedAtAction(nameof(GetById), new { id = created.GradeId }, created);
        }

        /// <summary>
        /// Updates an existing employee grade.
        /// </summary>
        /// <param name="id">The ID of the employee grade to update.</param>
        /// <param name="gradeDto">The updated employee grade data.</param>
        /// <returns>The updated employee grade if successful.</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(EmployeeGradeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeGradeDto gradeDto)
        {
            if (!_user.IsSuperAdmin())
                return Forbid();
            if (gradeDto == null)
                return BadRequest(new { message = "Employee grade data cannot be null" });
            if (id != gradeDto.GradeId)
                return BadRequest(new { message = "ID in route must match ID in request body" });
            var existing = await _employeeGradeService.GetEmployeeGradeAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Employee grade with ID {id} not found" });
            gradeDto.EditedBy = _user.UserIdInt();
            var updated = await _employeeGradeService.UpdateEmployeeGradeAsync(gradeDto);
            return Ok(updated);
        }

        /// <summary>
        /// Deletes an employee grade by its ID.
        /// </summary>
        /// <param name="id">The ID of the employee grade to delete.</param>
        /// <returns>No content if deletion is successful.</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_user.IsSuperAdmin())
                return Forbid();
            var existing = await _employeeGradeService.GetEmployeeGradeAsync(id);
            if (existing == null)
                return NotFound(new { message = $"Employee grade with ID {id} not found" });
            await _employeeGradeService.DeleteEmployeeGradeAsync(id, _user.UserIdInt());
            return NoContent();
        }

        /// <summary>
        /// Retrieves all employee grades for a specific company.
        /// </summary>
        /// <param name="companyId">The company ID to filter employee grades.</param>
        /// <returns>A list of employee grades for the specified company.</returns>
        [HttpGet("company/{companyId}")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeGradeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByCompanyId(Guid companyId)
        {
            var grades = await _employeeGradeService.GetByCompanyIdAsync(companyId);
            return Ok(grades);
        }
    }
}
