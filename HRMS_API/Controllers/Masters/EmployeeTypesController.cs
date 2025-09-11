using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Masters
{
    /// <summary>
    /// Controller for managing Employee Types.
    /// Provides endpoints to create, read, update, and delete employee types.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeTypesController : ControllerBase
    {
        private readonly IEmployeeTypeService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the EmployeeTypesController class.
        /// </summary>
        /// <param name="service">Service for employee type business logic.</param>
        public EmployeeTypesController(IEmployeeTypeService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Gets all employee types.
        /// </summary>
        /// <returns>HTTP 200 with IEnumerable EmployeeTypesDto.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var empTypes = await _service.GetAllEmployeeTypesAsync();
            return Ok(empTypes);
        }

        /// <summary>
        /// Gets a specific employee type by ID.
        /// </summary>
        /// <param name="id">Employee type ID.</param>
        /// <returns>HTTP 200 with EmployeeTypesDto if found, otherwise HTTP 404.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var empType = await _service.GetEmployeeTypeAsync(id);
            if (empType == null)
                return NotFound();
            return Ok(empType);
        }

        /// <summary>
        /// Creates a new employee type.
        /// </summary>
        /// <param name="empTypeDto">Employee type data.</param>
        /// <returns>HTTP 201 with created EmployeeTypesDto, or HTTP 400/500 on error.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeTypeDto empTypeDto)
        {
            if (empTypeDto == null)
                return BadRequest();

            empTypeDto.CreatedBy = _user.UserIdInt();

            var createdDto = await _service.CreateEmployeeTypeAsync(empTypeDto);
            if (createdDto == null)
                return StatusCode(500, "A problem happened while handling your request.");

            return CreatedAtAction(nameof(GetById), new { id = createdDto.EmpTypeId }, createdDto);
        }

        /// <summary>
        /// Updates an existing employee type.
        /// </summary>
        /// <param name="empTypeDto">Updated employee type data.</param>
        /// <returns>HTTP 204 on success, HTTP 400/404 on error.</returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EmployeeTypeDto empTypeDto)
        {
            if (empTypeDto == null)
                return BadRequest();

            var empType = await _service.GetEmployeeTypeAsync(empTypeDto.EmpTypeId);
            if (empType == null)
                return NotFound();

            empTypeDto.EditedBy = _user.UserIdInt();

            var result = await _service.UpdateEmployeeTypeAsync(empTypeDto);

            return Ok(result);
        }

        /// <summary>
        /// Deletes a employee type by ID.
        /// </summary>
        /// <param name="id">Employee type ID.</param>
        /// <returns>HTTP 204 on success, HTTP 404 if not found.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var empType = await _service.GetEmployeeTypeAsync(id);
            if (empType == null)
                return NotFound();

            var userId = _user.UserIdInt();

            await _service.DeleteEmployeeTypeAsync(id, userId);

            return NoContent();
        }
    }
}
