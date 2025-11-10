using HRMS_Application.Interfaces.Metadata;
using HRMS_Domain.Models.DTOs.HrMsAppMetadata;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class HrMsAppMetadataController : ControllerBase
    {
        private readonly IHrMsAppMetadataService _service;

        public HrMsAppMetadataController(IHrMsAppMetadataService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HrMsAppMetadataResponseDto>>> GetAll(CancellationToken cancellationToken)
        {
            var data = await _service.GetAllAsync(cancellationToken);
            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<HrMsAppMetadataResponseDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var item = await _service.GetByIdAsync(id, cancellationToken);
            if (item == null)
                return NotFound("Record not found.");

            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<HrMsAppMetadataResponseDto>> Create([FromBody] HrMsAppMetadataRequestDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<HrMsAppMetadataResponseDto>> Update(int id, [FromBody] HrMsAppMetadataRequestDto dto, CancellationToken cancellationToken)
        {
            var updated = await _service.UpdateAsync(id, dto, cancellationToken);
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(id, cancellationToken);
            return NoContent();
        }
    }
}
