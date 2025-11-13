

using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Configuration;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Security;

namespace HRMS_API.Controllers.Talent_Acquistion
{
   
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PreofferTemplatesController : ControllerBase
    {
        private readonly IPreOfferMasterService _service;
        private readonly CurrentUserAccessor _user; // same as you use currently
        private readonly PermissionSettings _options; // if needed for permission
       

        public PreofferTemplatesController(
            IPreOfferMasterService service,
            CurrentUserAccessor user,
          IOptions<PermissionSettings> options
           )
        {
            _service = service;
            _user = user;
            _options = options.Value;
           
        }

        [HttpGet("PreofferTemplates")]
        public async Task<ActionResult<PagedResult<PreofferTemplateDto>>> GetPreofferTemplates(
    [FromQuery] short? id,
    [FromQuery] short? branchId,
    [FromQuery] int? pageNo,
    [FromQuery] int? pageSize,
    [FromQuery] Guid? companyId,
    CancellationToken ct)
        {
            if (!companyId.HasValue || companyId.Value == Guid.Empty)
                return BadRequest("companyId is required.");

            // 👌 Now safe, companyId is NOT null
            var result = await _service.GetPreofferTemplatesAsync(
                id,
                branchId,
                companyId.Value,   // <-- SAFE Guid
                pageNo,
                pageSize,
                ct
            );

            if (result == null || !result.Items.Any())
            {
                return Ok(new PagedResult<PreofferTemplateDto>
                {
                    Items = new List<PreofferTemplateDto>(),
                    TotalCount = 0,
                    PageNo = pageNo ?? 0,
                    PageSize = pageSize ?? 0
                });
            }

            return Ok(result);
        }


        [Authorize]
        [HttpPost("PreofferTemplates")]
        public async Task<IActionResult> AddPreofferTemplate(
     [FromBody] PreofferTemplateRequest request,
     CancellationToken ct)
        {
            if (!int.TryParse(_user.UserId, out int userId))
                return Unauthorized("Invalid or missing User ID in token.");

            if (request == null)
                return BadRequest("Request body is required.");

            

                    
           
                if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters, ct))
                    throw new SecurityException("You do not have permission.");
          

            // Call service (service will perform its own validation & auditing)
            var dto = await _service.AddPreofferTemplateAsync(request, userId, ct);

            // You may return the created DTO/location if desired. Keeping original behavior:
            return StatusCode(StatusCodes.Status201Created);
        }


        [Authorize]
        [HttpPut("PreofferTemplates")]
        public async Task<IActionResult> UpdatePreofferTemplate(
            [FromQuery] short id,
            [FromBody] PreofferTemplateRequest request,
            CancellationToken ct)
        {
            if (id <= 0) return BadRequest("Invalid PreofferId.");
            if (!int.TryParse(_user.UserId, out int userId)) return Unauthorized("Invalid or missing User ID in token.");
            if (request == null) return BadRequest("Request body is required.");

           
                // permission check if required
                if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters, ct))
                    throw new SecurityException("You do not have permission.");

               
            var result = await _service.UpdatePreofferTemplateAsync(id, request, userId, ct);
            if (!result) return NotFound($"PreofferTemplate with Id={id} not found.");

            return Ok("Preoffer template updated successfully.");
        }

        [Authorize]
        [HttpDelete("PreofferTemplates")]
        public async Task<IActionResult> DeletePreofferTemplate([FromQuery] short id, CancellationToken ct)
        {
            if (id <= 0) return BadRequest("Invalid PreofferId.");
            if (!int.TryParse(_user.UserId, out int userId)) return Unauthorized("Invalid or missing User ID in token.");

            
            
                if (!await _user.HasPermissionAsync(userId, _options.GlobalMasters.GlobalManageMasters, ct))
                    throw new SecurityException("You do not have permission.");
            

            var deleted = await _service.DeletePreofferTemplateAsync(id, userId, ct);
            if (!deleted) return NotFound();

            return NoContent();
        }
    }

}
