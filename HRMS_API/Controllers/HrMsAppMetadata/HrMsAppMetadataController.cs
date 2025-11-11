using HRMS_Application.Interfaces.Metadata;
using HRMS_Domain.Models.DTOs.HrMsAppMetadata;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers
{
    /// <summary>
    /// Controller for managing HRMS application metadata.
    /// </summary>
    [Route("api/hrmsappmetadata")]
    [ApiController]
    public class HrMsAppMetadataController : ControllerBase
    {
        private readonly IHrMsAppMetadataService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="HrMsAppMetadataController"/> class.
        /// </summary>
        /// <param name="service">The service for handling HRMS application metadata operations.</param>
        public HrMsAppMetadataController(IHrMsAppMetadataService service)
        {
            _service = service;
        }

        ///// <summary>
        ///// Retrieves all HRMS application metadata records.
        ///// </summary>
        ///// <param name="cancellationToken">The cancellation token to observe when the operation is canceled.</param>
        ///// <returns>A list of <see cref="HrMsAppMetadataResponseDto"/> representing all records.</returns>
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<HrMsAppMetadataResponseDto>>> GetAll(CancellationToken cancellationToken)
        //{
        //    var data = await _service.GetAllAsync(cancellationToken);
        //    return Ok(data);
        //}

        ///// <summary>
        ///// Retrieves a specific HRMS application metadata record by its identifier.
        ///// </summary>
        ///// <param name="id">The identifier of the HRMS application metadata record.</param>
        ///// <param name="cancellationToken">The cancellation token to observe when the operation is canceled.</param>
        ///// <returns>The requested <see cref="HrMsAppMetadataResponseDto"/> record if found, otherwise a <see cref="NotFoundResult"/>.</returns>
        //[HttpGet("{id:int}")]
        //public async Task<ActionResult<HrMsAppMetadataResponseDto>> GetById(int id, CancellationToken cancellationToken)
        //{
        //    var item = await _service.GetByIdAsync(id, cancellationToken);
        //    if (item == null)
        //        return NotFound("Record not found.");

        //    return Ok(item);
        //}

        ///// <summary>
        ///// Creates a new HRMS application metadata record.
        ///// </summary>
        ///// <param name="dto">The <see cref="HrMsAppMetadataRequestDto"/> object containing the metadata to create.</param>
        ///// <param name="cancellationToken">The cancellation token to observe when the operation is canceled.</param>
        ///// <returns>A <see cref="CreatedAtActionResult"/> with the newly created record.</returns>
        //[HttpPost]
        //public async Task<ActionResult<HrMsAppMetadataResponseDto>> Create([FromBody] HrMsAppMetadataRequestDto dto, CancellationToken cancellationToken)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var created = await _service.CreateAsync(dto, cancellationToken);
        //    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        //}

        ///// <summary>
        ///// Updates an existing HRMS application metadata record.
        ///// </summary>
        ///// <param name="id">The identifier of the HRMS application metadata record to update.</param>
        ///// <param name="dto">The <see cref="HrMsAppMetadataRequestDto"/> object containing the updated metadata.</param>
        ///// <param name="cancellationToken">The cancellation token to observe when the operation is canceled.</param>
        ///// <returns>The updated <see cref="HrMsAppMetadataResponseDto"/> record.</returns>
        //[HttpPut("{id:int}")]
        //public async Task<ActionResult<HrMsAppMetadataResponseDto>> Update(int id, [FromBody] HrMsAppMetadataRequestDto dto, CancellationToken cancellationToken)
        //{
        //    var updated = await _service.UpdateAsync(id, dto, cancellationToken);
        //    return Ok(updated);
        //}

        ///// <summary>
        ///// Deletes an HRMS application metadata record by its identifier.
        ///// </summary>
        ///// <param name="id">The identifier of the HRMS application metadata record to delete.</param>
        ///// <param name="cancellationToken">The cancellation token to observe when the operation is canceled.</param>
        ///// <returns>A <see cref="NoContentResult"/> indicating the deletion was successful.</returns>
        //[HttpDelete("{id:int}")]
        //public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        //{
        //    await _service.DeleteAsync(id, cancellationToken);
        //    return NoContent();
        //}
    }
}
