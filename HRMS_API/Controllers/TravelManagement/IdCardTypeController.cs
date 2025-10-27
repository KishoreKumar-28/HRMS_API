using HRMS_Application.Interfaces.Master;
using HRMS_Application.Models.DTOs.Master;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_API.Controllers.Master
{
    /// <summary>
    /// Controller for managing IdCard Types.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class IdCardTypeController : ControllerBase
    {
        private readonly IIdCardTypeService _service;
        private readonly CurrentUserAccessor _user;
        /// <summary>
        /// Initializes a new instance of the <see cref="IdCardTypeController"/> class.
        /// </summary>
        /// <param name="service">Service for IdCardType operations.</param>
        public IdCardTypeController(IIdCardTypeService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        /// <summary>
        /// Gets all IdCard Types.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token to monitor for cancellation requests.</param>
        /// <returns>Returns a list of all IdCard Types.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Gets a specific IdCard Type by its ID.
        /// </summary>
        /// <param name="id">The ID of the IdCard Type.</param>
        /// <param name="cancellationToken">The cancellation token to monitor for cancellation requests.</param>
        /// <returns>Returns the IdCard Type if found, otherwise returns a 404 Not Found.</returns>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return result != null ? Ok(result) : NotFound(new { Message = "IdCardType not found" });
        }

        /// <summary>
        /// Creates a new IdCard Type.
        /// </summary>
        /// <param name="request">The data to create the IdCard Type.</param>
        /// <param name="cancellationToken">The cancellation token to monitor for cancellation requests.</param>
        /// <returns>Returns the Id of the created IdCard Type.</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] IdCardTypeRequestDto request, CancellationToken cancellationToken)
        {
            int userId = _user.UserIdInt();
            var id = await _service.CreateAsync(request, userId, cancellationToken);
            return Ok(new { Message = "IdCardType created successfully", Id = id });
        }

        /// <summary>
        /// Updates an existing IdCard Type.
        /// </summary>
        /// <param name="id">The ID of the IdCard Type to update.</param>
        /// <param name="request">The updated data for the IdCard Type.</param>
        /// <param name="cancellationToken">The cancellation token to monitor for cancellation requests.</param>
        /// <returns>Returns a success message after updating the IdCard Type.</returns>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] IdCardTypeRequestDto request, CancellationToken cancellationToken)
        {
            int userId = _user.UserIdInt();
            await _service.UpdateAsync(id, request, userId, cancellationToken);
            return Ok(new { Message = "IdCardType updated successfully" });
        }

        /// <summary>
        /// Deletes an existing IdCard Type by its ID.
        /// </summary>
        /// <param name="id">The ID of the IdCard Type to delete.</param>
        /// <param name="cancellationToken">The cancellation token to monitor for cancellation requests.</param>
        /// <returns>Returns a success message after deleting the IdCard Type.</returns>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(id, cancellationToken);
            return Ok(new { Message = "IdCardType deleted successfully" });
        }
    }
}
