using HRMS_API.Interfaces.Master;
using HRMS_Domain.Models.DTOs.TravelManagement;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRMS_API.Controllers.Master
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoryMasterController : ControllerBase
    {
        private readonly ICategoryMasterService _service;
        private readonly CurrentUserAccessor _user;

        public CategoryMasterController(ICategoryMasterService service, CurrentUserAccessor user)
        {
            _service = service;
            _user = user;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CategoryMasterRequestDto request, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            var id = await _service.CreateAsync(request, userId, cancellationToken);
            return Ok(new { Message = "Category created successfully", Id = id });
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CategoryMasterRequestDto request, CancellationToken cancellationToken)
        {
            var userId = _user.UserIdInt();
            await _service.UpdateAsync(id, request, userId, cancellationToken);
            return Ok(new { Message = "Category updated successfully" });
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _service.DeleteAsync(id, cancellationToken);
            return Ok(new { Message = "Category deleted successfully" });
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _service.GetAllAsync(cancellationToken);
            return Ok(result);
        }
    }
}
