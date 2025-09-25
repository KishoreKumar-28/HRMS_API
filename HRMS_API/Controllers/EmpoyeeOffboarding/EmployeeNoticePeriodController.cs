using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.EmpoyeeOffboarding
{
    /// <summary>
    /// Controller for managing Employee Notice Period.
    /// Provides endpoints to manage notice period for employees.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeNoticePeriodController : ControllerBase
    {
        private readonly IEmployeeNoticePeriodService _service;
        private readonly CurrentUserAccessor _user;

        /// <summary>
        /// Initializes a new instance of the EmployeeNoticePeriodController class.
        /// </summary>
        /// <param name="service">Service for employee notice period business logic.</param>
        public EmployeeNoticePeriodController(IEmployeeNoticePeriodService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Gets all employee notice periods.
        /// </summary>
        /// <returns>HTTP 200 with EmployeeNoticePeriodDto</returns>
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var noticePeriods = await _service.GetAllEmployeeNoticePeriodsAsync();
            return Ok(noticePeriods);
        }

        /// <summary>
        /// Gets a specific notice period by employee type ID or notice ID.
        /// </summary>
        /// <param name="empTypeId">Employee Type ID.</param>
        /// <param name="id">Notice period ID.</param>
        /// <returns>HTTP 200 with NoticePeriodDto if found, otherwise HTTP 404.</returns>
        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int empTypeId,int? id)
        {
            var noticePeriod = await _service.GetEmployeeNoticePeriodAsync(empTypeId, id);
            if (noticePeriod == null)
                return NotFound();
            return Ok(noticePeriod);
        }

        /// <summary>
        /// Creates a new notice period.
        /// </summary>
        /// <param name="noticePeriodDto">Notice period data.</param>
        /// <returns>HTTP 201 with created NoticePeriodDto, or HTTP 400/500 on error.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmployeeNoticePeriodDto noticePeriodDto)
        {
            if (noticePeriodDto == null)
                return BadRequest();

            noticePeriodDto.CreatedBy = _user.UserIdInt();

            var createdDto = await _service.CreateEmployeeNoticePeriodAsync(noticePeriodDto);
            if (createdDto == null)
                return StatusCode(500, "A problem happened while handling your request.");

            return CreatedAtAction(nameof(GetById), new { id = createdDto.EmpNoticeId }, createdDto);
        }

        /// <summary>
        /// Updates an existing notice period.
        /// </summary>
        /// <param name="noticePeriodDto">Updated notice period data.</param>
        /// <returns>HTTP 204 on success, HTTP 400/404 on error.</returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] EmployeeNoticePeriodDto noticePeriodDto)
        {
            if (noticePeriodDto == null)
                return BadRequest();

            var noticePeriod = await _service.GetEmployeeNoticePeriodAsync(noticePeriodDto.EmpTypeId, noticePeriodDto.EmpNoticeId);
            if (noticePeriod == null)
                return NotFound();

            noticePeriodDto.EditedBy = _user.UserIdInt();

            var result = await _service.UpdateEmployeeNoticePeriodAsync(noticePeriodDto);

            return Ok(result);
        }

        /// <summary>
        /// Deletes a notice period by ID.
        /// </summary>
        /// <param name="id">Notice period ID.</param>
        /// <returns>HTTP 204 on success, HTTP 404 if not found.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var noticePeriod = await _service.GetEmployeeNoticePeriodAsync(id);
            if (noticePeriod == null)
                return NotFound();

            var userId = _user.UserIdInt();

            await _service.DeleteEmployeeNoticePeriodAsync(id, userId);

            return NoContent();
        }
    }
}
